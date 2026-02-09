using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // ===============================
        // AUTH / USERS
        // ===============================
        public DbSet<User> Users { get; set; } = null!;

        // ===============================
        // CORE APPLICATION TABLES
        // ===============================
        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<Athlete> Athletes { get; set; } = null!;

        // ===============================
        // ANALYTICS (CSV IMPORTED)
        // ===============================
        public DbSet<MedalStat> Medalstat { get; set; } = null!;

        // ===============================
        // FAST / PRE-AGGREGATED ANALYTICS
        // ===============================
        public DbSet<AthleteEvent> AthleteEvents { get; set; } = null!;
        public DbSet<CountryMedalSummary> CountryMedalSummaries { get; set; } = null!;
        public DbSet<AthleteMedalSummary> AthleteMedalSummaries { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===============================
            // COUNTRY
            // ===============================
            modelBuilder.Entity<Country>()
                .HasKey(c => c.Code);

            // ===============================
            // USERS (JWT / AUTH)
            // ===============================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(150);
                entity.Property(u => u.Password).HasMaxLength(200);
                entity.Property(u => u.Role).HasMaxLength(50);
            });

            // ===============================
            // ATHLETE EVENTS (RAW DATASET)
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

            // ===============================
            // COUNTRY MEDAL SUMMARY (FAST)
            // ===============================
            modelBuilder.Entity<CountryMedalSummary>(entity =>
            {
                entity.ToTable("country_medal_summary");
                entity.HasKey(e => new { e.NOC, e.Country });

                entity.Property(e => e.NOC).HasMaxLength(10);
                entity.Property(e => e.Country).HasMaxLength(200);
            });

            // ===============================
            // ATHLETE MEDAL SUMMARY
            // ===============================
            modelBuilder.Entity<AthleteMedalSummary>(entity =>
            {
                entity.ToTable("athlete_medal_summary");
                entity.HasKey(e => new { e.Name, e.Sport, e.Country });
            });

            // ===============================
            // IGNORE DTOs (NOT DATABASE TABLES)
            // ===============================
            modelBuilder.Ignore<Sport>();
            modelBuilder.Ignore<AthleteDetails>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
