using Microsoft.AspNetCore.Mvc;
using WeatherApi.DTOs;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route(ApiRoutes.V1 + "/weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }
    
    [HttpGet("{city?}")]
    public WeatherResponse Get(string city = "Kraków")
    {
        return _weatherService.Get(city);
    }
}