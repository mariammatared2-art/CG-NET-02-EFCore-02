using ConsoleApp18.Data.Configurations;
using ConsoleApp18.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18.Data
{
    internal class EventHubDbContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; } = null!;
        public DbSet<Profile> Profiles { get; set; } = null!;
        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Attendee> Attendees { get; set; } = null!;
        public DbSet<Badge> Badges { get; set; } = null!;
        public DbSet<EventRegistration> Registrations { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EventHubDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Attendee>().OwnsOne(a => a.HomeAddress);

            modelBuilder.Entity<Organizer>(entity =>
            {
                entity.ToTable("Organizers");
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Name).IsRequired().HasMaxLength(150);
                entity.Property(o => o.CompanyName).HasMaxLength(150).IsRequired(false);
                entity.Property(o => o.IsVerified).IsRequired();
            });

            modelBuilder.Entity<Profile>(entity =>
            {
                entity.ToTable("Profiles");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Bio).IsRequired().HasMaxLength(1000);
                entity.Property(p => p.WebsiteUrl).HasMaxLength(250).IsRequired(false);
                entity.Property(p => p.LogoUrl).HasMaxLength(250).IsRequired(false);

                entity.HasOne(p => p.Organizer)
                      .WithOne(o => o.Profile)
                      .HasForeignKey<Profile>(p => p.OrganizerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.ApplyConfiguration(new EventConfiguration());
            modelBuilder.ApplyConfiguration(new EventRegistrationConfiguration());
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is Event && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                }
                entry.Property("LastModified").CurrentValue = DateTime.UtcNow;
            }
        }
    }
}
    
