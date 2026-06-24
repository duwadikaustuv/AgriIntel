using AgriIntel.Application.DTOs;

namespace AgriIntel.Application.Interfaces;

public interface ISoilClient
{
    Task<SoilDataDto> GetSoilDataAsync(double lat, double lon, CancellationToken ct);
}