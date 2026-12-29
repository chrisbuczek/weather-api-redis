# Weather API – To-Do

**Goal:** `GET /api/weather/{city}` returns weather from [Visual Crossing](https://www.visualcrossing.com/weather-api), cached in Redis for 12 h.

**Stack:** .NET 10 Web API (controllers), Redis, xUnit, Docker, hosted on [Render](https://render.com) (free)

## 1. Setup

- [x] Get a free Visual Crossing API key
- [x] Install Docker Desktop, then start Redis: `docker run -d --name weather-redis -p 6379:6379 redis`
      docker run -d --name redis -p 6379:6379 redis
- [x] Add a .NET `.gitignore`: `dotnet new gitignore`
- [x] Create the solution with `WeatherApi` (`dotnet new webapi --use-controllers`) and `WeatherApi.Tests` (`dotnet new xunit`)
      dotnet new xunit -o WeatherApi.Tests
      dotnet sln add WeatherApi.Tests
      dotnet add WeatherApi.Test reference WeatherApi

## 2. Hardcoded endpoint

- [x] Create a `WeatherResponse` DTO (city, temperature, conditions, humidity)
- [x] Create `IWeatherService` / `WeatherService` returning hardcoded data; register it in DI
- [x] Create `WeatherController` with `GET /api/v1/weather/{city}`

## 3. Deploy the API (Render)

- [ ] Add a multi-stage `Dockerfile` in the repo root (build: `mcr.microsoft.com/dotnet/sdk:10.0`, run: `mcr.microsoft.com/dotnet/aspnet:10.0`) and a `.dockerignore` (`bin`, `obj`, `.git`, `.idea`)
- [ ] Test locally: `docker build -t weather-api .`, then `docker run --rm -p 8080:8080 weather-api`
- [ ] Push the repo to GitHub
- [ ] On Render, create a **Web Service** from the repo (runtime: Docker, plan: Free) and set `PORT=8080` (the .NET image's default port)
- [ ] Check `https://<app>.onrender.com/api/weather/london`; each push to `main` now redeploys

## 4. Configuration

- [ ] Store secrets outside the code, never in `appsettings.json`:
  - Local: `dotnet user-secrets` with `WeatherApi:ApiKey` and `ConnectionStrings:Redis` (`localhost:6379`)
  - Production: set `WeatherApi__ApiKey` in Render's environment variables (Redis is added in step 7)
- [ ] Put the non-secret `WeatherApi:BaseUrl` (`https://weather.visualcrossing.com`) in `appsettings.json`
- [ ] Bind to a `WeatherApiOptions` class and validate on startup

## 5. Third-party API

- [ ] Create a typed `HttpClient` (`IWeatherClient` / `WeatherClient`) with a 10 s timeout
- [ ] Call `{BaseUrl}/VisualCrossingWebServices/rest/services/timeline/{city}?unitGroup=metric&key={ApiKey}&contentType=json` (URL-encode the city)
- [ ] Map the result to `WeatherResponse` and replace the hardcoded data

## 6. Redis cache

- [ ] Add `Microsoft.Extensions.Caching.StackExchangeRedis` and register `AddStackExchangeRedisCache`
- [ ] In `WeatherService`, use `IDistributedCache`: check cache → on miss call the API → save with 12 h expiration; log hits and misses
- [ ] Use the key `weather:{city}` (trimmed, lowercase); cache only successful responses
- [ ] If Redis is down, log it and call the API directly

## 7. Deploy Redis (Render Key Value)

- [ ] On Render, create a **Key Value** instance (Redis-compatible, plan: Free) in the same region as the API
- [ ] Set `ConnectionStrings__Redis` on the web service to the internal address as `host:6379` (without `redis://`)
- [ ] Redeploy, request the same city twice, and confirm in the logs that the second is a cache hit

## 8. Errors and rate limiting

- [ ] Add a global exception handler (`IExceptionHandler`) returning `ProblemDetails`
- [ ] Return `400` for an invalid city, `503` when the weather API is unavailable
- [ ] Log errors with `ILogger`, without exposing the API key
- [ ] Add the built-in rate limiter (`AddRateLimiter`): 60 requests/min per IP, returning `429`
- [ ] On Render, set `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` and check that the limiter sees the client IP, not the proxy's

## 9. Test and document by AI

- [ ] Unit test `WeatherService`: cache hit, cache miss, invalid city, API failure, Redis down
- [ ] Manually check that a repeated request is served from Redis, and that `400`, `429` and `503` work
- [ ] Write `README.md`: description, live URL, setup, configuration, example request, [project link](https://roadmap.sh/projects/weather-api-wrapper-service)
