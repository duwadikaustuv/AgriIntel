namespace AgriIntel.Application.Interfaces;

public interface IWeatherClient
{
    Task<double> GetAnnualRainfallAsync(double lat, double lon, CancellationToken ct);
    Task<double> GetAverageTemperatureAsync(double lat, double lon, CancellationToken ct);
}