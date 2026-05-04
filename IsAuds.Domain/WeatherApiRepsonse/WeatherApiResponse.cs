using System.ComponentModel;
using System.Text.Json.Serialization;
using IsAuds.Domain.Models;

namespace IsAuds.Domain.WeatherApiRepsonse;

public class WeatherApiResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("main")]
    public WeatherMain MainWeatherData { get; set; }
    
    [JsonPropertyName("wind")]
    public WeatherWind Wind { get; set; }
}

public class WeatherMain
{
    [JsonPropertyName("temp")]
    public decimal Temperature {get; set;}
    
    [JsonPropertyName("feels_like")]
    public decimal FeelsLike { get; set; }
    
    [JsonPropertyName("temp_min")]
    public decimal MinimumTemperature {get; set;}
    
    [JsonPropertyName("temp_max")]
    public decimal MaximumTemperature {get; set;}
}

public class WeatherWind
{
    [JsonPropertyName("speed")]
    public decimal Speed { get; set; }
    
    [JsonPropertyName("deg")]
    public int Degress { get; set; }
}

//
// "main": {
//     "temp": 283.97,
//     "feels_like": 283.25,
//     "temp_min": 283.97,
//     "temp_max": 283.97,
//     "pressure": 1015,
//     "humidity": 82,
//     "sea_level": 1015,
//     "grnd_level": 963
// },
//
// {
// "coord": {
//     "lon": 21.4333,
//     "lat": 42
// },
// "weather": [
// {
//     "id": 300,
//     "main": "Drizzle",
//     "description": "light intensity drizzle",
//     "icon": "09d"
// },
// {
// "id": 501,
// "main": "Rain",
// "description": "moderate rain",
// "icon": "10d"
// }
// ],
// "base": "stations",
// "main": {
//     "temp": 283.97,
//     "feels_like": 283.25,
//     "temp_min": 283.97,
//     "temp_max": 283.97,
//     "pressure": 1015,
//     "humidity": 82,
//     "sea_level": 1015,
//     "grnd_level": 963
// },
// "visibility": 10000,
// "wind": {
//     "speed": 2.57,
//     "deg": 250
// },
// "rain": {
//     "1h": 1.02
// },
// "clouds": {
//     "all": 100
// },
// "dt": 1776877602,
// "sys": {
//     "type": 1,
//     "id": 7023,
//     "country": "MK",
//     "sunrise": 1776829395,
//     "sunset": 1776878521
// },
// "timezone": 7200,
// "id": 785842,
// "name": "Skopje",
// "cod": 200
// }