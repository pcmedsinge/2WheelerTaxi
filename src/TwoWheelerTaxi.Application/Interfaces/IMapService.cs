using TwoWheelerTaxi.Domain.ValueObjects;

namespace TwoWheelerTaxi.Application.Interfaces;

/// <summary>
/// Abstraction for map services. Allows swapping between providers (OpenStreetMap, Google Maps, etc.)
/// </summary>
public interface IMapService
{
    /// <summary>
    /// Calculate distance between two coordinates in kilometers.
    /// </summary>
    Task<decimal> CalculateDistanceAsync(Coordinates source, Coordinates destination);

    // Future methods (Phase 3+):
    // Task<IEnumerable<AddressSuggestion>> GetAddressSuggestionsAsync(string query);
    // Task<Coordinates> GeocodeAsync(string address);
    // Task<string> ReverseGeocodeAsync(Coordinates coordinates);
}
