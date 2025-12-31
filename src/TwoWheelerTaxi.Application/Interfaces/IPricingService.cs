namespace TwoWheelerTaxi.Application.Interfaces;

public interface IPricingService
{
    Task<decimal> CalculateFareAsync(decimal distanceKm);
}
