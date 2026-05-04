using IsAuds.Domain.Dto;

namespace IsAuds.Service.Interface;

public interface IWeatherApiClient
{
    Task<EventWeatherDto> GetWeatherForecastForCityAndCountry(string city, string country);
}