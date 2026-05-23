using System.Text.Json;
using IsAuds.Domain.Dto;
using IsAuds.Domain.Models;
using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IsAuds.Web.Controllers;

[ApiController]
[Route("api/external/events")]
public class ExternalEventsController : ControllerBase
{
    private readonly IInboundEventEntryService _service;

    public ExternalEventsController(IInboundEventEntryService service)
    {
        _service = service;
    }

    [HttpPost]
    [EnableRateLimiting("external-api")]
    public async Task<IActionResult> ReceiveEvent([FromBody] InboundEventRequest request)
    {
        var apiClient = HttpContext.Items["ApiClient"] as ApiClient;

        if (apiClient is null)
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { error = "Title is required" });
        }
        if (request.StartDate >= request.EndDate)
        {
            return BadRequest(new { error = "StartDate must be before EndDate" });
        }
        var payload = JsonSerializer.Serialize(request);

        var entry = await _service.CreateAsync(payload, apiClient.Id);
        

        return Accepted(new
        {
            id = entry.Id,
            status = "pending",
            message = "Event queued for processing"
        });
    }
    
    [HttpGet("{id}/status")]
    [EnableRateLimiting("external-api")]
    public async Task<IActionResult> GetStatus(
        Guid id, CancellationToken ct)
    {
        var entry = await _service.GetByIdNotNull(id);

        return Ok(new
        {
            id = entry.Id,
            status = entry.Status.ToString().ToLower(),
            receivedAt = entry.ReceivedAt,
            processedAt = entry.ProcessedAt,
            createdEventId = entry.CreatedEventId,
            error = entry.ErrorMessage
        });
    }
}