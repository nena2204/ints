using IsAuds.Domain.Dto;

namespace IsAuds.Service.Interface;

public interface IWeatherService
{
    Task<EventWeatherDto> GetWeatherDataForEventIdAsync(Guid eventId);
}