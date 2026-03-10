using System.Diagnostics.CodeAnalysis;
using IsAuds.Web.Mapper;
using IsAuds.Web.Response;
using Microsoft.AspNetCore.Mvc;

namespace IsAuds.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    public readonly EventMapper _eventMapper;

    public EventsController(EventMapper eventMapper)
    {
        _eventMapper = eventMapper;
    }

    [HttpGet]
    public async Task<List<EventResponse>> GetAll()
    {
        return await _eventMapper.GetAll();
    }
    // /api/Events/by-id/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var result = await _eventMapper.GetById(id);
        if (result == null)
        {
            return NotFound();
        }
        
        return Ok(result);
    }
}