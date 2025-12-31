using TwoWheelerTaxi.Application.Interfaces;

namespace TwoWheelerTaxi.Application.Services;

public class PricingService : IPricingService
{
    private readonly IPricingConfigRepository _pricingConfigRepository;

    public PricingService(IPricingConfigRepository pricingConfigRepository)
    {
        _pricingConfigRepository = pricingConfigRepository;
    }

    public async Task<decimal> CalculateFareAsync(decimal distanceKm)
    {
        var pricingConfig = await _pricingConfigRepository.GetActivePricingConfigAsync();

        if (pricingConfig == null)
        {
            // Default pricing if no config found
            const decimal defaultBaseFare = 20m;
            const decimal defaultRatePerKm = 6m;
            return defaultBaseFare + (defaultRatePerKm * distanceKm);
        }

        return pricingConfig.CalculateFare(distanceKm);
    }
}
