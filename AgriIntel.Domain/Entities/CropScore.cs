using AgriIntel.Domain.Enums;

namespace AgriIntel.Domain.Entities;

public class CropScore
{
    public CropType Crop { get; set; }
    public int Score { get; set; } // 0-100
    public string Suitability { get; set; } = string.Empty; // "Excellent", "Good", "Moderate", "Poor", "Unsuitable"
    public string Reason { get; set; } = string.Empty;
}