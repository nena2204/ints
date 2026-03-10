using EventsManagement.Domain.Common;

namespace IsAuds.Domain.Models;

public class Seat : BaseEntity
{
    public string Row { get; set; }
    public int Number { get; set; }
    public string? Label { get; set; }
    public bool IsAccessible { get; set; }

    public Guid SectionId { get; set; }

    public Section Section { get; set; } = null!; 
}