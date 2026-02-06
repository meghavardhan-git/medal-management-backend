using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Country> Countries { get; set; } = null!;

        // ✅ ADD THIS
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Country primary key
            modelBuilder.Entity<Country>().HasKey(c => c.Code);

            // Country seed data
            modelBuilder.Entity<Country>().HasData(
                new Country { Code = "USA", Name = "United States", Gold = 39, Silver = 41, Bronze = 33 },
                new Country { Code = "IND", Name = "India", Gold = 7, Silver = 9, Bronze = 11 },
                new Country { Code = "CHN", Name = "China", Gold = 38, Silver = 32, Bronze = 18 }
            );

            // (Optional but good practice)
            base.OnModelCreating(modelBuilder);
        }
    }
}
