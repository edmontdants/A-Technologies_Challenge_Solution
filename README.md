# A-Technologies_Challenge_Solution
This is the Challenge Solution for .NET Backend Developer Position at A-Technologies

Basic in-memory ASP.NET Core Web API for blocking countries by country code and checking IPs via ipapi.co.

## Run

1. `dotnet restore`
2. `dotnet run --project src/BDBlockedCountriesApi`
3. Open `http://localhost:5239/swagger` to access Swagger UI on http profile or `http://localhost:7262/swagger` if https profile.

## Endpoints (examples)

- POST /api/countries/block { "countryCode": "EG" }
- POST /api/countries/temporal-block { "countryCode": "EG", "durationMinutes": 60 }
- DELETE /api/countries/block/EG
- GET /api/countries/blocked
- GET /api/ip/lookup?ipAddress=8.8.8.8
- GET /api/ip/check-block
- GET /api/logs/blocked-attempts
