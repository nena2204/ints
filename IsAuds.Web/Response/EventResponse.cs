using IsAuds.Domain.Dto;

namespace IsAuds.Web.Response;

public record EventResponse(
    string Name,
    string Description,
    string ImageUrl,
    DateTime StartDate,
    DateTime EndDate,
    string? VenueName,
    string? VenueCity,
    string? VenueCountry,
    EventWeatherDto? WeatherData
    );