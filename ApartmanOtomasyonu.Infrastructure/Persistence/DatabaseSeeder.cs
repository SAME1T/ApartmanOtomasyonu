using System;
using System.Linq;
using System.Threading.Tasks;
using ApartmanOtomasyonu.Domain.Entities;
using ApartmanOtomasyonu.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BCrypt.Net;

namespace ApartmanOtomasyonu.Infrastructure.Persistence
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Admin User
            if (!await context.Users.AnyAsync(u => u.Email == "admin@apartman.local"))
            {
                var adminUser = new User
                {
                    FullName = "System Admin",
                    Email = "admin@apartman.local",
                    Role = Role.Admin,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsApproved = true // Admin her zaman onaylı
                };
                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();
            }

            // 2. Tüm Admin kullanıcılarını otomatik onayla
            var unapprovedAdmins = await context.Users
                .Where(u => u.Role == Role.Admin && !u.IsApproved)
                .ToListAsync();
            
            foreach (var admin in unapprovedAdmins)
            {
                admin.IsApproved = true;
            }
            
            if (unapprovedAdmins.Any())
            {
                await context.SaveChangesAsync();
            }
        }
    }
}

