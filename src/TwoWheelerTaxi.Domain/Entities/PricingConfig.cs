namespace TwoWheelerTaxi.Domain.Entities;

/// <summary>
/// Represents pricing configuration for fare calculation.
/// </summary>
public class PricingConfig : BaseEntity
{
    /// <summary>
    /// Base fare charged for every ride (e.g., ₹20).
    /// </summary>
    public decimal BaseFare { get; set; }

    /// <summary>
    /// Rate charged per kilometer (e.g., ₹6/km).
    /// </summary>
    public decimal RatePerKm { get; set; }

    /// <summary>
    /// Surge multiplier during high demand (default 1.0).
    /// </summary>
    public decimal SurgeMultiplier { get; set; } = 1.0m;

    /// <summary>
    /// Whether this config is currently active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When this pricing config becomes effective.
    /// </summary>
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this pricing config expires (null = no expiry).
    /// </summary>
    public DateTime? EffectiveTo { get; set; }

    /// <summary>
    /// Calculates fare for given distance.
    /// </summary>
    public decimal CalculateFare(decimal distanceKm)
    {
        return (BaseFare + (RatePerKm * distanceKm)) * SurgeMultiplier;
    }
}
