using EventsManagement.Domain.Common;

namespace IsAuds.Domain.Models;

public class EventSectionPricing : BaseAuditableEntity<EventsAppUser>
{
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";

    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;

    public Section Section { get; set; } = null!;
    public Guid SectionId { get; set; }
}