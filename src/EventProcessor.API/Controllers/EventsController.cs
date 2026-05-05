using EventProcessor.Core.Interfaces;
using EventProcessor.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventProcessor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventProcessingService _processingService;
    private readonly IEventRepository _repository;

    public EventsController(IEventProcessingService processingService, IEventRepository repository)
    {
        _processingService = processingService;
        _repository = repository;
    }

    /// <summary>Ingest a new event for processing.</summary>
    [HttpPost("ingest")]
    public async Task<IActionResult> Ingest([FromBody] IncomingEvent incomingEvent)
    {
        if (incomingEvent is null)
            return BadRequest("Request body is required.");

        await _processingService.ProcessEventAsync(incomingEvent);
        return Accepted(new { message = "Event received and queued for processing." });
    }

    /// <summary>Get all successfully processed events.</summary>
    [HttpGet("processed")]
    public async Task<IActionResult> GetProcessed()
    {
        var events = await _repository.GetProcessedEventsAsync();
        return Ok(events);
    }

    /// <summary>Get all failed events including retry counts and failure reasons.</summary>
    [HttpGet("failed")]
    public async Task<IActionResult> GetFailed()
    {
        var events = await _repository.GetFailedEventsAsync();
        return Ok(events);
    }
}
