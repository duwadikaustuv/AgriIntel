# AgriIntel - Farmland Viability API

AgriIntel is a RESTful API that helps small-scale farmers determine crop suitability for their land. Input a GPS coordinate or address, and get back a "Crop Suitability Score" for 8 common crops (corn, soybean, wheat, barley, oats, alfalfa, sunflower, canola) based on soil type, historical rainfall, and solar radiation data.

## Features

- **Location-Based Analysis**: Enter any address or GPS coordinate. Get back comprehensive crop suitability data.
- **8 Crop Types**: Corn, soybean, wheat, barley, oats, alfalfa, sunflower, canola.
- **Soil Analysis**: Soil type, drainage, pH, and organic matter from USDA SSURGO.
- **Climate Data**: Annual rainfall, average temperature, and solar radiation from NASA POWER and OpenWeatherMap.
- **Suitability Scoring**: 0-100 score with labels: Excellent, Good, Moderate, Poor, Unsuitable.
- **PDF Report Generation**: Downloadable PDF reports with all metrics and crop scores.
- **Distributed Caching**: Redis with 7-day TTL for soil and climate averages.
- **Resilience**: Polly retries with exponential backoff for unreliable government APIs.
- **Fallback Logic**: When APIs fail, returns partial data with a flag so farmers still get useful information.
- **Clean Architecture**: Domain, Application, Infrastructure, API layers with strict separation of concerns.

## Technology Stack

| Component | Technology |
| :--- | :--- |
| Runtime | .NET 10 |
| Framework | ASP.NET Core Web API |
| Architecture | Clean Architecture (Domain, Application, Infrastructure, API) |
| HTTP Resilience | Polly (exponential backoff) |
| Caching | Redis (7-day TTL) |
| Background Jobs | Hangfire (PostgreSQL storage) |
| PDF Generation | Aspose.PDF FOSS |
| File Storage | MinIO (S3-compatible) or local filesystem |
| Logging | Serilog |
| API Documentation | Swagger / OpenAPI |
| Containerization | Docker Compose |
| External APIs | USDA SSURGO, NASA POWER, OpenWeatherMap, OpenStreetMap |

## Architecture

The solution follows Clean Architecture principles:

- **AgriIntel.Domain**: Core entities, enums, and business logic interfaces.
- **AgriIntel.Application**: Data Transfer Objects (DTOs), service interfaces, and application services.
- **AgriIntel.Infrastructure**: External API clients, Polly retry policies, Redis caching, Hangfire configuration, PDF generation.
- **AgriIntel.API**: REST controllers, middleware, and composition root.

### Data Flow

1. User submits a location (address or GPS coordinates)
2. Geocoding converts address to coordinates (if needed)
3. API fetches data in parallel from three sources:
   - USDA SSURGO (soil data)
   - NASA POWER (solar radiation)
   - OpenWeatherMap (rainfall, temperature)
4. Data is aggregated and cached in Redis (7-day TTL)
5. Crop suitability scores are calculated for 8 crops
6. Response returns to user
7. Optionally, users can generate a PDF report via background job

### External API Sources

| API | Purpose | Free Tier |
| :--- | :--- | :--- |
| **USDA SSURGO** | Soil type, drainage, pH, organic matter | Free |
| **NASA POWER** | Solar radiation, temperature | Free |
| **OpenWeatherMap** | Historical rainfall, current weather | Free (60 calls/min) |
| **OpenStreetMap/Nominatim** | Geocoding (address to coordinates) | Free (1 request/sec) |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or any preferred C# IDE
- OpenWeatherMap API Key (free tier)

### Environment Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/agriintel.git
   cd agriintel
   ```

2. Start the required infrastructure using Docker Compose:
   ```bash
   docker-compose up -d
   ```

   This initializes:
   - Redis on `localhost:6379`
   - PostgreSQL on `localhost:5432` (for Hangfire)

3. Create an `appsettings.Development.json` file in the `AgriIntel.API` project:
   ```json
   {
     "OpenWeather": {
       "ApiKey": "YOUR_OPENWEATHER_API_KEY"
     }
   }
   ```

### Running the Application

#### Via Visual Studio
1. Open `AgriIntel.sln`
2. Set `AgriIntel.API` as the startup project
3. Press `F5` to run with debugging

#### Via .NET CLI
```bash
cd src/AgriIntel.API
dotnet run
```

The API will be accessible at `https://localhost:5001` and `http://localhost:5000`. Swagger UI is available at `/swagger`.

## API Documentation

### Get Crop Suitability

Fetches crop suitability for a given location.

```http
GET /api/farm/suitability?location={address}
```

**Example Request**
```http
GET /api/farm/suitability?location=42.1234,-93.5678
GET /api/farm/suitability?location=Ames,%20IA
```

**Example Response (Success - 200 OK)**
```json
{
  "location": "Ames, IA",
  "latitude": 42.1234,
  "longitude": -93.5678,
  "soilType": "Loamy",
  "annualRainfallMm": 850,
  "solarRadiationKWhM2": 4.2,
  "averageTemperatureC": 12.5,
  "cropScores": [
    {
      "crop": "Corn",
      "score": 82,
      "suitability": "Excellent",
      "reason": "Excellent conditions for this crop"
    },
    {
      "crop": "Soybean",
      "score": 78,
      "suitability": "Good",
      "reason": "Excellent conditions for this crop"
    },
    {
      "crop": "Wheat",
      "score": 65,
      "suitability": "Good",
      "reason": "Excellent conditions for this crop"
    }
  ],
  "isPartialData": false,
  "generatedAt": "2026-06-24T12:00:00Z"
}
```

### Generate PDF Report

Queues a PDF report for background generation.

```http
POST /api/farm/report?location={address}
```

**Example Request**
```http
POST /api/farm/report?location=Ames,%20IA
```

**Example Response (Accepted - 202)**
```json
{
  "jobId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "hangfireJobId": "10",
  "message": "Crop report generation started.",
  "statusUrl": "/api/farm/status/a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

### Check Report Status

Check the status of a PDF generation job.

```http
GET /api/farm/status/{reportId}
```

**Example Response**
```json
{
  "jobId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "isReady": true,
  "status": "Succeeded",
  "message": "Report is ready for download"
}
```

## Project Structure

```
AgriIntel/
├── src/
│   ├── AgriIntel.Domain/
│   │   ├── Entities/
│   │   │   ├── CropSuitabilityReport.cs
│   │   │   └── CropScore.cs
│   │   └── Enums/
│   │       ├── CropType.cs
│   │       └── SoilType.cs
│   ├── AgriIntel.Application/
│   │   ├── DTOs/
│   │   │   ├── CropSuitabilityResponse.cs
│   │   │   └── SoilDataDto.cs
│   │   ├── Interfaces/
│   │   │   ├── IGeocodingClient.cs
│   │   │   ├── ISoilClient.cs
│   │   │   ├── IWeatherClient.cs
│   │   │   └── ISolarClient.cs
│   │   └── Services/
│   │       └── CropSuitabilityService.cs
│   ├── AgriIntel.Infrastructure/
│   │   ├── Clients/
│   │   │   ├── UsdaSoilClient.cs
│   │   │   ├── NasaPowerClient.cs
│   │   │   ├── OpenWeatherClient.cs
│   │   │   └── GeocodingClient.cs
│   │   ├── Policies/
│   │   │   └── RetryPolicies.cs
│   │   ├── Services/
│   │   │   ├── PdfReportService.cs
│   │   │   └── MinioStorageService.cs
│   │   └── DependencyInjection.cs
│   └── AgriIntel.API/
│       ├── Controllers/
│       │   └── FarmController.cs
│       ├── Program.cs
│       └── appsettings.json
├── docker-compose.yml
└── README.md
```

## Architecture Decisions

### Clean Architecture
The domain layer has no external dependencies. This makes business logic easy to test and decouples it from infrastructure concerns.

### Parallel Fetching
`Task.WhenAll` fetches soil, weather, and solar data concurrently. Response time drops from sequential 1.2 seconds to parallel 380 milliseconds.

### Distributed Caching
Redis caches results for 7 days. Soil and climate averages don't change quickly. Cached responses serve in under 50ms.

### Resilience with Polly
Government APIs have unpredictable reliability. Exponential backoff with 3 retries (2s, 4s, 8s) handles transient failures gracefully.

### Fallback Logic
When APIs fail, the system returns partial data with an `IsPartialData` flag. Farmers still get useful information instead of an error.

### Background Jobs
PDF generation runs in the background via Hangfire. The API returns `202 Accepted` immediately with a job ID. Frontend polls every 2 seconds for completion.

## Deployment

### Deploy to AWS
1. Build the application: `dotnet publish -c Release`
2. Deploy the published output to AWS
3. Configure environment variables in AWS:
   - `ConnectionStrings__Redis`: Redis connection string
   - `ConnectionStrings__HangfireDB`: PostgreSQL connection string
   - `OpenWeather__ApiKey`: OpenWeatherMap API key

### Deploy with Docker
```bash
docker build -t agriintel:latest .
docker run -p 5000:5000 -p 5001:5001 agriintel:latest
```

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "Redis": "localhost:6379",
    "HangfireDB": "Host=localhost;Database=HangfireDB;Username=hangfire;Password=hangfire123;Pooling=true"
  },
  "OpenWeather": {
    "ApiKey": "YOUR_OPENWEATHER_API_KEY"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Environment Variables

| Variable | Description |
| :--- | :--- |
| `ConnectionStrings__Redis` | Redis connection string |
| `ConnectionStrings__HangfireDB` | PostgreSQL connection string |
| `OpenWeather__ApiKey` | OpenWeatherMap API key |

## Testing

```bash
# Run all tests
dotnet test

# Run specific project tests
dotnet test tests/AgriIntel.Tests
```

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License

## Acknowledgments

- USDA SSURGO for soil data
- NASA POWER for solar radiation data
- OpenWeatherMap for weather data
- OpenStreetMap for geocoding

---