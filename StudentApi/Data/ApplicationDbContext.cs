using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using StudentApi.Models;

namespace StudentApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // optionsBuilder.UseLazyLoadingProxies(false); // Disable lazy loading
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Country)
                .WithMany()
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.State)
                .WithMany()
                .HasForeignKey(s => s.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.City)
                .WithMany()
                .HasForeignKey(s => s.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<State>()
                .HasOne(s => s.Country)
                .WithMany(c => c.States)
                .HasForeignKey(s => s.CountryId);

            modelBuilder.Entity<City>()
                .HasOne(c => c.State)
                .WithMany(s => s.Cities)
                .HasForeignKey(c => c.StateId);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId);

            // Seed data for countries, states, cities
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed sample countries, states, and cities
            modelBuilder.Entity<Country>().HasData(
                new Country { CountryId = 1, CountryName = "United States", CountryCode = "US" },
                new Country { CountryId = 2, CountryName = "India", CountryCode = "IN" }
            );

            modelBuilder.Entity<State>().HasData(
                new State { StateId = 1, StateName = "California", CountryId = 1 },
                new State { StateId = 2, StateName = "Texas", CountryId = 1 },
                new State { StateId = 3, StateName = "Maharashtra", CountryId = 2 },
                new State { StateId = 4, StateName = "Karnataka", CountryId = 2 }
            );

            modelBuilder.Entity<City>().HasData(
                new City { CityId = 1, CityName = "Los Angeles", StateId = 1 },
                new City { CityId = 2, CityName = "San Francisco", StateId = 1 },
                new City { CityId = 3, CityName = "Houston", StateId = 2 },
                new City { CityId = 4, CityName = "Dallas", StateId = 2 },
                new City { CityId = 5, CityName = "Mumbai", StateId = 3 },
                new City { CityId = 6, CityName = "Pune", StateId = 3 },
                new City { CityId = 7, CityName = "Bangalore", StateId = 4 },
                new City { CityId = 8, CityName = "Mysore", StateId = 4 }
            );
        }
    }
}