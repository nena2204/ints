using EventsManagement.Domain.Common;

namespace IsAuds.Domain.Models;

public class SeatReservation : BaseAuditableEntity<EventsAppUser>
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    
    public Seat Seat { get; set; } = null!;
    public Guid SeatId { get; set; }
    
    public Reservation Reservation { get; set; } = null!;
    public Guid ReservationId { get; set; }

    public Ticket? Ticket { get; set; }
}