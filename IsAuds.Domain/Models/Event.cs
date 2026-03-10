using EventsManagement.Domain.Common;
using EventsManagement.Domain.Enums;
using IsAuds.Domain.Models;

namespace IsAuds.Domain.Models;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public EventStatus Status { get; set; }
    public string? ImageUrl { get; set; }

    public Guid VenueId { get; set; }
    public Venue Venue { get; set; } = null!;
    
    public string UserId { get; set; }
    public EventsAppUser User { get; set; } = null!;
}