using Microsoft.AspNetCore.Http.HttpResults;

namespace WeatherApiRedis.Endpoints;

public static class HelloEndpoints
{
    public static IEndpointRouteBuilder MapHelloEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/hello")
            .WithTags("Hello");

        group.MapGet("/", GetHello)
            .WithName(nameof(GetHello))
            .WithSummary("Returns a hello world greeting.");

        return app;
    }

    private static Ok<HelloResponse> GetHello() =>
        TypedResults.Ok(new HelloResponse("Hello World!"));
}

public sealed record HelloResponse(string Message);
