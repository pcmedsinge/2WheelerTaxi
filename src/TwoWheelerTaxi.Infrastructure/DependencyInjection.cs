using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Infrastructure.Data;
using TwoWheelerTaxi.Infrastructure.Repositories;
using TwoWheelerTaxi.Infrastructure.Services.Maps;

namespace TwoWheelerTaxi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IRiderRepository, RiderRepository>();
        services.AddScoped<ICommuterRepository, CommuterRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPricingConfigRepository, PricingConfigRepository>();

        // External Services
        services.AddScoped<IMapService, MockMapService>();

        return services;
    }
}
