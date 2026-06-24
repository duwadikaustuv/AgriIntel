namespace AgriIntel.Application.Interfaces;

public interface ISolarClient
{
    Task<double> GetSolarRadiationAsync(double lat, double lon, CancellationToken ct);
}