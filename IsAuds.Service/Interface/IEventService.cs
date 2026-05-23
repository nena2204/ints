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
    
    public Task<PaginatedResult<Event>> GetAllPagedAsync(int pageNumber, int pageSize);

    // Get all events with included eventpricing, section and venue;
    Task<List<Event>> GetAllEventsAsyncWithEventPricingWothoutInclude();
    Task<List<Event>> GetAllEventsAsyncWithEventPricingUsingInclude();
    public Task<Event> UploadImageById(Guid eventId, string fileName, string contentType, int size, byte[] data);
    public Task<Event> UpdateImagePathByIdAsync(Guid eventId, string path);
    public Task<ICollection<Event>> AddRangeAsync(List<Event> dtos);
}