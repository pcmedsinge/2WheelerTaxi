using Microsoft.EntityFrameworkCore;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Infrastructure.Data;

namespace TwoWheelerTaxi.Infrastructure.Repositories;

public class PricingConfigRepository : IPricingConfigRepository
{
    private readonly AppDbContext _context;

    public PricingConfigRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PricingConfig?> GetActivePricingConfigAsync()
    {
        return await _context.PricingConfigs
            .AsNoTracking()
            .Where(p => p.IsActive && p.EffectiveFrom <= DateTime.UtcNow)
            .Where(p => p.EffectiveTo == null || p.EffectiveTo > DateTime.UtcNow)
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefaultAsync();
    }
}
