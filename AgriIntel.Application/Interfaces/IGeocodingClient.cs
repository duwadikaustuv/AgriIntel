using AgriIntel.Application.DTOs;

namespace AgriIntel.Application.Interfaces;

public interface IGeocodingClient
{
    Task<(double Lat, double Lon)> GeocodeAsync(string address, CancellationToken ct);
}