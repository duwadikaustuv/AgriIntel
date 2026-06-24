using AgriIntel.Domain.Entities;

namespace AgriIntel.Application.DTOs;

public class CropSuitabilityResponse
{
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string SoilType { get; set; } = string.Empty;
    public double AnnualRainfallMm { get; set; }
    public double SolarRadiationKWhM2 { get; set; }
    public double AverageTemperatureC { get; set; }
    public List<CropScoreDto> CropScores { get; set; } = new();
    public bool IsPartialData { get; set; }
    public DateTime GeneratedAt { get; set; }
}

public class CropScoreDto
{
    public string Crop { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Suitability { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}