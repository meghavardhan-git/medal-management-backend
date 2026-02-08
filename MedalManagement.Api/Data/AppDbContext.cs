using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // 🔹 Raw dataset table
        public DbSet<AthleteEvent> AthleteEvents { get; set; }

        // 🔹 Pre-aggregated summary table (FAST)
        public DbSet<CountryMedalSummary> CountryMedalSummaries { get; set; }

        public DbSet<AthleteMedalSummary> AthleteMedalSummaries { get; set; }


        // 🔹 Auth / users (from JWT work)
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===============================
            // athlete_events (raw dataset)
            // ===============================
            modelBuilder.Entity<AthleteEvent>(entity =>
            {
                entity.ToTable("athlete_events");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.Name).HasMaxLength(300);
                entity.Property(e => e.Sex).HasMaxLength(10);
                entity.Property(e => e.Team).HasMaxLength(200);
                entity.Property(e => e.NOC).HasMaxLength(10);
                entity.Property(e => e.Games).HasMaxLength(50);
                entity.Property(e => e.Season).HasMaxLength(20);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Sport).HasMaxLength(200);
                entity.Property(e => e.Event).HasMaxLength(300);
                entity.Property(e => e.Medal).HasMaxLength(50);
            });

            // ==================================
            // country_medal_summary (FAST TABLE)
            // ==================================
            modelBuilder.Entity<CountryMedalSummary>(entity =>
            {
                entity.ToTable("country_medal_summary");

                // Composite Primary Key
                entity.HasKey(e => new { e.NOC, e.Country });

                entity.Property(e => e.NOC).HasMaxLength(10);
                entity.Property(e => e.Country).HasMaxLength(200);
            });

            // ===============================
            // Users (JWT / Auth)
            // ===============================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Name).HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(150);
                entity.Property(u => u.Password).HasMaxLength(200);
                entity.Property(u => u.Role).HasMaxLength(50);
            });

            modelBuilder.Entity<AthleteMedalSummary>(entity =>
            {
                entity.ToTable("athlete_medal_summary");
                entity.HasKey(e => new { e.Name, e.Sport, e.Country });
            });


        }
    }
}
