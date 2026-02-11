
using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // ===============================
        // AUTH
        // ===============================
        public DbSet<User> Users { get; set; } = null!;

        // ===============================
        // CORE APPLICATION
        // ===============================
        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<Athlete> Athletes { get; set; } = null!;

        // ===============================
        // ANALYTICS (CSV IMPORTED)
        // ===============================
        public DbSet<MedalStat> Medalstat { get; set; } = null!;

        // ===============================
        // FAST / PRE-AGGREGATED TABLES
        // ===============================
        public DbSet<CountryMedalSummary> CountryMedalSummaries { get; set; } = null!;
        public DbSet<AthleteMedalSummary> AthleteMedalSummaries { get; set; } = null!;
        public DbSet<AthleteEvent> AthleteEvents { get; set; } = null!;

        public DbSet<SportCountryMedalSummary> SportCountryMedalSummaries { get; set; }
        public DbSet<SportAthleteMedalSummary> SportAthleteMedalSummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===============================
            // USERS
            // ===============================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(150);
                entity.Property(u => u.Password).HasMaxLength(200);
                entity.Property(u => u.Role).HasMaxLength(50);
            });

            modelBuilder.Entity<SportCountryMedalSummary>(entity =>
            {
                entity.ToTable("sport_country_medal_summary");
                entity.HasKey(e => new { e.Sport, e.NOC });
            });

            modelBuilder.Entity<SportAthleteMedalSummary>(entity =>
            {
                entity.ToTable("sport_athlete_medal_summary");
                entity.HasKey(e => new { e.Sport, e.Name });
            });


            // ===============================
            // COUNTRY
            // ===============================
            modelBuilder.Entity<Country>()
                .HasKey(c => c.Code);

            // ===============================
            // MEDAL STAT (CSV TABLE)
            // ===============================
            modelBuilder.Entity<MedalStat>()
                .HasKey(m => m.Id); // REQUIRED for EF stability

            // ===============================
            // COUNTRY MEDAL SUMMARY
            // ===============================
            modelBuilder.Entity<CountryMedalSummary>(entity =>
            {
                entity.ToTable("country_medal_summary");
                entity.HasKey(e => new { e.NOC, e.Country });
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
            // ATHLETE EVENTS (RAW DATASET)
            // ===============================
            modelBuilder.Entity<AthleteEvent>(entity =>
            {
                entity.ToTable("athlete_events");
                entity.HasKey(e => e.ID);
            });

            // ===============================
            // IGNORE DTOs (NOT TABLES)
            // ===============================
            modelBuilder.Ignore<AthleteDetails>();
            modelBuilder.Ignore<MedalSummary>();

            base.OnModelCreating(modelBuilder);
        }
    }
}