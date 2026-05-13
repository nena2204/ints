using IsAuds.Domain.Models;

namespace IsAuds.Service.Interface;

public interface ITicketService
{
    public Task<Ticket> Issue(Guid eventId, Guid seatReservationId);
}