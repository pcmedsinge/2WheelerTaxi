namespace TwoWheelerTaxi.Domain.ValueObjects;

/// <summary>
/// Represents a location with address and coordinates.
/// </summary>
public record Location
{
    public string Address { get; init; } = string.Empty;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }

    public Location(string address, decimal latitude, decimal longitude)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be empty.", nameof(address));

        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");

        Address = address;
        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    private Location() { }

    public Coordinates ToCoordinates() => new(Latitude, Longitude);

    public override string ToString() => $"{Address} ({Latitude}, {Longitude})";
}
