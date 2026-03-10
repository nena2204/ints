using IsAuds.Domain.Dto;
using IsAuds.Domain.Models;

namespace IsAuds.Service.Interface;

public interface IEventService
{
    Task<List<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(Guid id);
    Task<Event> InsertAsync(EventDto dto);
    Task<Event> UpdateAsync(Guid id, EventDto dto);
    Task<Event> DeleteAsync(Guid id);
}