using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IsAuds.Web.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TicketController: ControllerBase
{
    private readonly ITicketService _ticketService;
    
    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }
    
    [HttpPost("create_ticket")]
    public async Task<IActionResult> CreateTicket([FromQuery] Guid eventId, [FromQuery] Guid seat_reservation_id)
    {
        var result = await _ticketService.Issue(eventId, seat_reservation_id);
        return Ok(result);
    }
}