using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Seed Pricing Config if none exists
        if (!context.PricingConfigs.Any())
        {
            var pricingConfig = new PricingConfig
            {
                Id = Guid.NewGuid(),
                BaseFare = 20.00m,      // ₹20 base fare
                RatePerKm = 6.00m,      // ₹6 per km
                SurgeMultiplier = 1.0m, // No surge initially
                IsActive = true,
                EffectiveFrom = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            context.PricingConfigs.Add(pricingConfig);
        }

        // Seed a test Rider if none exists
        if (!context.Riders.Any())
        {
            var rider = new Rider
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Rajesh Kumar",
                Phone = "9876543210",
                Email = "rajesh.rider@test.com",
                ApprovalStatus = ApprovalStatus.Approved,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Riders.Add(rider);
        }

        // Seed a test Commuter if none exists
        if (!context.Commuters.Any())
        {
            var commuter = new Commuter
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Priya Sharma",
                Phone = "9123456780",
                Email = "priya.commuter@test.com",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Commuters.Add(commuter);
        }

        await context.SaveChangesAsync();
    }
}
