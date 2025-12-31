using Microsoft.Extensions.DependencyInjection;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Application.Services;

namespace TwoWheelerTaxi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Services
        services.AddScoped<IRiderService, RiderService>();
        services.AddScoped<ICommuterService, CommuterService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
