using Microsoft.EntityFrameworkCore;
using Lab0.Models;

namespace Lab0.Models;

public class AppDbContext : DbContext
{
    public DbSet<Travel> Travels { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(@"Data Source=d:\data\Travel-gr1.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Travel>()
            .HasData(
                new Travel()
                {
                    Id = 1,
                    Name = "Wiosenna podróż do Tatr",
                    StartDate = new DateOnly(2025, 5, 1), 
                    EndDate = new DateOnly(2025, 5, 7),
                    StartPlace = "Kraków", 
                    EndPlace = "Zakopane", 
                    Participants = "Janek, Ania",
                    TourGuide = "Marek"
                },
                new Travel()
                {

                    Id = 2,
                    Name = "Letnia przygoda w Grecji", 
                    StartDate = new DateOnly(2025, 7, 15), 
                    EndDate = new DateOnly(2025, 7, 25),
                    StartPlace = "Warszawa", 
                    EndPlace = "Ateny", 
                    Participants = "Katarzyna, Adam", 
                    TourGuide = "Julia"
                },

                new Travel()
                {
                    Id = 3,
                    Name = "Zimowy wypoczynek w Szkocji",
                    StartDate = new DateOnly(2025, 12, 10),
                    EndDate = new DateOnly(2025, 12, 20),
                    StartPlace = "Gdańsk",
                    EndPlace = "Edynburg",
                    Participants = "Marek, Ola, Piotr",
                    TourGuide = "Anna"
                },
                new Travel()
                {
                    Id = 4,
                    Name = "Jesienna eksploracja Włoch", 
                    StartDate = new DateOnly(2025, 10, 5), 
                    EndDate = new DateOnly(2025, 10, 12), 
                    StartPlace = "Poznań", 
                    EndPlace = "Rzym", 
                    Participants = "Kasia, Michał, Tomasz",
                    TourGuide = "Ewa"
                }
            );
        modelBuilder.Entity<Organization>()
            .HasData(
                new Organization()
                {
                    Id = 1,
                    Name = "Wsei",
                    Address = "Kraków"
                },
                new Organization()
                {
                    Id = 2,
                    Name = "PKP",
                    Address = "Polska"
                }
            );

    }

public DbSet<Lab0.Models.Organization> Organization { get; set; } = default!;
}