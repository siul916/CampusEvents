using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Tests;

[Route("__test-only/fault")]
public sealed class TestOnlyFaultController : Controller
{
    public const string FaultMarker = "InternalFixtureExceptionMarker";

    [HttpGet]
    public IActionResult Index() => throw new InvalidOperationException(FaultMarker);
}
