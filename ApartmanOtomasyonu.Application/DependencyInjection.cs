using Microsoft.Extensions.DependencyInjection;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Application.Services;

namespace ApartmanOtomasyonu.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IApartmentService, ApartmentService>();
            services.AddScoped<IFinanceService, FinanceService>();
            services.AddScoped<ITicketService, TicketService>();
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
