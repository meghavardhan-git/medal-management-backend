using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // ---------- Database Tables ----------
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<Athlete> Athletes { get; set; } = null!;

        // ✅ CSV imported analytics table
        public DbSet<MedalStat> Medalstat { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- Country ----------
            modelBuilder.Entity<Country>()
                .HasKey(c => c.Code);

            // ---------- Ignore DTOs (not database tables) ----------
            modelBuilder.Ignore<Sport>();
            modelBuilder.Ignore<AthleteDetails>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
