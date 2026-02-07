using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<Athlete> Athletes { get; set; } = null!;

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

            // ---------- Athlete ----------


            // (Optional but good practice)
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Athlete>().HasData(
                new Athlete
                {
                    Id = 1,
                    Name = "Neeraj Chopra",
                    Sport = "Athletics",
                    Country = "IND",
                    Image = "https://example.com/neeraj.jpg",
                    Gold = 1,
                    Silver = 0,
                    Bronze = 0
                },
                new Athlete
                {
                    Id = 2,
                    Name = "anusha",
                    Sport = "Badminton",
                    Country = "IND",
                    Image = "https://example.com/sindhu.jpg",
                    Gold = 1,
                    Silver = 0,
                    Bronze = 0
                },
                new Athlete
                {
                    Id = 3,
                    Name = "Katie Ledecky",
                    Sport = "Swimming",
                    Country = "USA",
                    Image = "https://example.com/katie.jpg",
                    Gold = 1,
                    Silver = 0,
                    Bronze = 0
                }
            );


            // ---------- Ignore Sport DTO ----------
            modelBuilder.Ignore<Sport>();
 

            // Ignore the DTO so EF Core doesn't try to map it as an entity
            modelBuilder.Ignore<AthleteDetails>();

        }
    }
}