using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.ValueObjects;

namespace TwoWheelerTaxi.Infrastructure.Services.Maps;

/// <summary>
/// Mock map service for Phase 1. Uses Haversine formula for distance calculation.
/// Can be replaced with real map provider (Google Maps, OpenStreetMap) in future.
/// </summary>
public class MockMapService : IMapService
{
    private const double EarthRadiusKm = 6371.0;

    public Task<decimal> CalculateDistanceAsync(Coordinates source, Coordinates destination)
    {
        // Haversine formula for calculating distance between two points on Earth
        var lat1 = ToRadians((double)source.Latitude);
        var lat2 = ToRadians((double)destination.Latitude);
        var deltaLat = ToRadians((double)(destination.Latitude - source.Latitude));
        var deltaLon = ToRadians((double)(destination.Longitude - source.Longitude));

        var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        var distance = EarthRadiusKm * c;

        // Round to 2 decimal places
        return Task.FromResult(Math.Round((decimal)distance, 2));
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
