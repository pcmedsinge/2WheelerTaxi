namespace TwoWheelerTaxi.Domain.ValueObjects;

/// <summary>
/// Represents geographical coordinates (latitude and longitude).
/// </summary>
public record Coordinates
{
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }

    public Coordinates(decimal latitude, decimal longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    private Coordinates() { }

    public override string ToString() => $"({Latitude}, {Longitude})";
}
