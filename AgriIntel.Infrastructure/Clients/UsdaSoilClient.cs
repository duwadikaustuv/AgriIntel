using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AgriIntel.Application.DTOs;
using AgriIntel.Application.Interfaces;

namespace AgriIntel.Infrastructure.Clients;

public class UsdaSoilClient : ISoilClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UsdaSoilClient> _logger;

    public UsdaSoilClient(HttpClient httpClient, ILogger<UsdaSoilClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.BaseAddress = new Uri("https://sdmservice.sc.egov.usda.gov/");
    }

    public async Task<SoilDataDto> GetSoilDataAsync(double lat, double lon, CancellationToken ct)
    {
        try
        {
            // USDA SSURGO API - simplified for demo
            // In production, use the actual REST API
            var url = $"api/soil?lat={lat}&lon={lon}";
            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("USDA API returned {StatusCode} for {Lat},{Lon}", response.StatusCode, lat, lon);
                return GetFallbackSoilData(lat, lon);
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new SoilDataDto
            {
                SoilType = root.TryGetProperty("soilType", out var soilType) ? soilType.GetString() ?? "Loamy" : "Loamy",
                Drainage = root.TryGetProperty("drainage", out var drainage) ? drainage.GetString() ?? "Moderate" : "Moderate",
                PH = root.TryGetProperty("pH", out var ph) ? ph.GetDouble() : 6.5,
                OrganicMatter = root.TryGetProperty("organicMatter", out var organic) ? organic.GetDouble() : 2.5
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch soil data from USDA for {Lat},{Lon}", lat, lon);
            return GetFallbackSoilData(lat, lon);
        }
    }

    private SoilDataDto GetFallbackSoilData(double lat, double lon)
    {
        // Fallback based on latitude (simplified)
        var soilType = lat > 40 ? "Loamy" : lat > 30 ? "Silty" : "Sandy";
        return new SoilDataDto
        {
            SoilType = soilType,
            Drainage = "Moderate",
            PH = 6.5,
            OrganicMatter = 2.5
        };
    }
}