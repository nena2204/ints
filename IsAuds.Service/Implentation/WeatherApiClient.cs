using System.Net.Http.Json;
using System.Runtime.InteropServices.JavaScript;
using IsAuds.Domain.Configuration;
using IsAuds.Domain.Dto;
using IsAuds.Domain.WeatherApiRepsonse;
using IsAuds.Service.Interface;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IsAuds.Service.Implentation;

public class WeatherApiClient : IWeatherApiClient
{
    
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherApiClient> _logger;
    private readonly WeatherApiSettings _settings;

    public WeatherApiClient(HttpClient httpClient, ILogger<WeatherApiClient> logger, IOptions<WeatherApiSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
    }
    
    public async Task<EventWeatherDto> GetWeatherForecastForCityAndCountry(string city, string country)
    {
        //weather?q=Skopje,MK&appid=8839f3801e1b62830dc35d17e5fa76cf
        var apiKey = _settings.ApiKey;
        var url = $"weather?q={city},{country}&appid={apiKey}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var weatherData = await response.Content.ReadFromJsonAsync<WeatherApiResponse>();

        return new EventWeatherDto()
        {
            Temperature = (double)weatherData.MainWeatherData.Temperature,
            FeelsLike = (double)weatherData.MainWeatherData.FeelsLike,
            TempMax = (double)weatherData.MainWeatherData.MaximumTemperature,
            TempMin = (double)weatherData.MainWeatherData.MinimumTemperature,
            Humidity = 1,
            WindSpeed = (double)weatherData.Wind.Speed,
            Condition = "",
            Description = "",
            Icon = "",
            RetrievedAt = DateTime.Now,
        };
    }
}