using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using ApartmanOtomasyonu.Infrastructure.Persistence;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Infrastructure.Repositories;
using ApartmanOtomasyonu.Infrastructure.Security;
using ApartmanOtomasyonu.Infrastructure.Services;

namespace ApartmanOtomasyonu.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}

