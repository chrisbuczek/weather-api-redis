namespace WeatherApi.DTOs;

public record WeatherResponse (
    string City,
    DateOnly Date,
    decimal Temperature,
    string Conditions,
    decimal Humidity
    );