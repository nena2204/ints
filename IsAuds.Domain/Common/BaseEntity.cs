namespace EventsManagement.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = default!;
}