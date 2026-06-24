namespace AgriIntel.Application.DTOs;

public class SoilDataDto
{
    public string SoilType { get; set; } = string.Empty;
    public string Drainage { get; set; } = string.Empty;
    public double PH { get; set; }
    public double OrganicMatter { get; set; }
}