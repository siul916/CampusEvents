using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
	private readonly ILogger<EventsController> _logger;

	public EventsController(ILogger<EventsController> logger)
	{
		_logger = logger;
	}

	public IActionResult Index()
	{
		var featuredEventTitle = "Student Research Showcase";
		_logger.LogInformation("Rendering the CEMS Events preview for {EventTitle}.", featuredEventTitle);
		return View(model: featuredEventTitle);
	}
}
