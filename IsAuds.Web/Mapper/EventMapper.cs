using System.CodeDom;
using IsAuds.Service.Interface;
using IsAuds.Web.Extensions;
using IsAuds.Web.Request;
using IsAuds.Web.Response;

namespace IsAuds.Web.Mapper;

public class EventMapper
{
    private readonly IEventService _eventService;
    private  readonly IFileUploadService _fileUploadService;
    private readonly IWeatherService _weatherService;

    public EventMapper(IEventService eventService, IFileUploadService fileUploadService, IWeatherService weatherService)
    {
        _eventService = eventService;
        _fileUploadService = fileUploadService;
        _weatherService = weatherService;
    }
    
    public async Task<EventResponse?> GetById(Guid id)
    {
        var result = await _eventService.GetByIdAsync(id);
        var weatherData = await _weatherService.GetWeatherDataForEventIdAsync(id);
        return result.ToResponse(weatherData);
    }

    public async Task<List<EventResponse>> GetAll()
    {
        var result = await _eventService.GetAllEventsAsyncWithEventPricingUsingInclude();
        return result.ToResponse();
    }

    public async Task<PaginatedResponse<EventResponse>> PaginatedGetAllAsync(PaginateRequest request)
    {
        var result = await _eventService.GetAllPagedAsync(request.PageNumber, request.PageSize);
        return result.ToPaginatedResponse(e => e.ToResponse());
    }

    public async Task<EventResponse> InsertAsync(EventRequest request)
    {
        var dto = request.ToDto();
        
        var result = await _eventService.InsertAsync(dto);
        
        return result.ToResponse();
    }

    public async Task<EventResponse> UpdateAsync(Guid id, EventRequest request)
    {
        var dto = request.ToDto();
        var result = await _eventService.UpdateAsync(id, dto);
        return result.ToResponse();
    }

    public async Task<EventResponse> DeleteAsync(Guid id)
    {
        var resut = await _eventService.DeleteAsync(id);
        return resut?.ToResponse();
    }

    public async Task<EventResponse> UploadImageByIdAsync(Guid eventId, IFormFile file)
    {
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);


        var result = await _eventService.UploadImageById(
            eventId,
            fileName: file.FileName,
            contentType: file.ContentType,
            size: (int) file.Length,
            data: memoryStream.ToArray());
        
        
        return result.ToResponse();
    }
    
    public async Task<EventResponse> UploadImageByIdInFileSystemAsync(Guid eventId, IFormFile file)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);

        var path = await _fileUploadService.UploadFileAsync(
            ms.ToArray(),
            file.FileName
        );

        var result = await _eventService.UpdateImagePathByIdAsync(eventId, path);

        return result.ToResponse();
    }
}