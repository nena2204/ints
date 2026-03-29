using EventsManagement.Domain.Common;

namespace IsAuds.Domain.Models;

public class EventsImages:BaseEntity
{
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public byte[] Data { get; set; }
    public long Size { get; set; }
}