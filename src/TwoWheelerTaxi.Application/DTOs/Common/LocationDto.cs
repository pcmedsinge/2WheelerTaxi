namespace TwoWheelerTaxi.Application.DTOs.Common;

/// <summary>
/// Represents a location with address and coordinates.
/// </summary>
public class LocationDto
{
    public string Address { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}
