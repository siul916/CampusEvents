using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class DevelopmentSeedTests
{
    private const string SeedOrganizerId = "seed-organizer-001";

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData(
        bool hasUnrelatedEvent, bool hasSampleEvent)
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
        var existingStart = clock.GetLocalNow().DateTime.AddDays(5);

        if (hasUnrelatedEvent || hasSampleEvent)
        {
            await using var setup = database.CreateContext();
            setup.Events.Add(new Event
            {
                Title = hasSampleEvent ? "Library Research Night" : "Unrelated Lecture",
                Description = "Existing data",
                Location = "Existing room",
                StartDateTime = existingStart,
                EndDateTime = existingStart.AddHours(1),
                Capacity = 25,
                Status = EventStatus.Published,
                CreatedAt = existingStart.AddDays(-1),
                Category = new Category { Name = "Academic" },
                Organizer = new ApplicationUser
                {
                    Id = hasSampleEvent ? SeedOrganizerId : "other-organizer",
                    DisplayName = "Existing organizer"
                }
            });
            await setup.SaveChangesAsync();
        }

        string[]? seededEvents = null;
        for (var run = 0; run < 2; run++)
        {
            await using (var context = database.CreateContext())
            {
                await DbInitializer.SeedAsync(context, clock);
            }

            await using var verify = database.CreateContext();
            var categories = await verify.Categories.OrderBy(category => category.Name)
                .Select(category => category.Name).ToListAsync();
            Assert.Equal(new[] { "Academic", "Career", "Social" }, categories);
            Assert.Equal(hasUnrelatedEvent ? 2 : 1, await verify.Users.CountAsync());

            var events = await verify.Events.OrderBy(item => item.Id).ToListAsync();
            var samples = events.Where(item => item.OrganizerId == SeedOrganizerId).ToList();
            Assert.Equal(5, samples.Count);
            Assert.Equal(5, samples.Select(item => item.Title).Distinct().Count());
            Assert.Equal(hasUnrelatedEvent ? 1 : 0, events.Count(item => item.OrganizerId != SeedOrganizerId));

            if (hasSampleEvent)
            {
                var retained = Assert.Single(samples, item => item.Title == "Library Research Night");
                Assert.Equal(existingStart, retained.StartDateTime);
                Assert.Equal(25, retained.Capacity);
            }

            var current = samples.Select(item => $"{item.Id}|{item.Title}|{item.StartDateTime:O}|{item.Capacity}").ToArray();
            if (seededEvents is not null)
            {
                Assert.Equal(seededEvents, current);
            }
            seededEvents = current;
            clock.Advance(TimeSpan.FromDays(1));
        }
    }
}
