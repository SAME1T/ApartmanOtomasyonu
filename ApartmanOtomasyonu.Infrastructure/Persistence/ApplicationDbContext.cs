using Microsoft.EntityFrameworkCore;
using ApartmanOtomasyonu.Domain.Entities;
using ApartmanOtomasyonu.Domain.Common;

namespace ApartmanOtomasyonu.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Charge> Charges { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users", "apartman");

                entity.HasKey(u => u.Id);

                entity.Property(u => u.Email)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(u => u.FullName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(u => u.PasswordHash)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(u => u.Role)
                    .HasConversion<int>()
                    .IsRequired();

                entity.Property(u => u.CreatedAt)
                    .IsRequired();

                entity.HasIndex(u => u.Email)
                    .IsUnique();
            });
            
            // Unit - Owner/Tenant relationships (Uni-directional)
            modelBuilder.Entity<Unit>()
               .HasOne(u => u.Owner)
               .WithMany()
               .HasForeignKey(u => u.OwnerId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Unit>()
               .HasOne(u => u.Tenant)
               .WithMany()
               .HasForeignKey(u => u.TenantId)
               .OnDelete(DeleteBehavior.Restrict);

            // Contract relationships
            modelBuilder.Entity<Contract>()
               .HasOne(c => c.ContractOwner)
               .WithMany()
               .HasForeignKey(c => c.OwnerId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
               .HasOne(c => c.Tenant)
               .WithMany()
               .HasForeignKey(c => c.TenantId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

