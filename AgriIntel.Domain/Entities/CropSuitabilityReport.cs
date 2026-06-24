using AgriIntel.Domain.Enums;

namespace AgriIntel.Domain.Entities;

public class CropSuitabilityReport
{
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string SoilType { get; set; } = string.Empty;
    public string SoilDrainage { get; set; } = string.Empty;
    public double SoilPH { get; set; }
    public double AnnualRainfallMm { get; set; }
    public double SolarRadiationKWhM2 { get; set; }
    public double AverageTemperatureC { get; set; }
    public List<CropScore> CropScores { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
    public bool IsPartialData { get; set; }
    public List<string> DataSources { get; set; } = new();
}