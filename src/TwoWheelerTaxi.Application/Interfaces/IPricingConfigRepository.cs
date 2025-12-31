using TwoWheelerTaxi.Domain.Entities;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IPricingConfigRepository
{
    Task<PricingConfig?> GetActivePricingConfigAsync();
}
