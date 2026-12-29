using WeatherApi.DTOs;

namespace WeatherApi.Services;

public class WeatherService
{
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(ILogger<WeatherService> logger)
    {
        _logger = logger;
    }

    public WeatherResponse Get(string city)
    {
        return new WeatherResponse(city, new DateOnly(2025, 12, 25), 15, "Good", 13);
    }
}