using Microsoft.EntityFrameworkCore;
using Lab0.Models;

namespace Lab0.Models;

public class AppDbContext : DbContext
{
    public DbSet<Travel> Travels { get; set; }
    public DbSet<Agency> Agencies { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Travel-gr1.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agency>()
            .HasData(
                new Agency()
                {
                    Id = 1,
                    Name = "Trzynaście Krain",
                    Email = "kontakt@trzynastiekain.pl"
                },
                new Agency()
                {
                    Id = 2,
                    Name = "Wędrowcy Świata",
                    Email = "info@wedrowcy-swiata.pl"
                },
                new Agency()
                {
                    Id = 3,
                    Name = "Przygoda w Naturze",
                    Email = "biuro@przygoda-w-naturze.pl"
                },
                new Agency()
                {
                    Id = 4,
                    Name = "Eko-Szlak",
                    Email = "kontakt@eko-szlak.pl"
                },
                new Agency()
                {
                    Id = 5,
                    Name = "Podróże Marzeń",
                    Email = "hello@podroze-marzen.pl"
                }
            );
        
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
                    TourGuide = "Marek",
                    AgencyId = 1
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
                    TourGuide = "Julia",
                    AgencyId = 1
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
                    TourGuide = "Anna",
                    AgencyId = 2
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
                    TourGuide = "Ewa",
                    AgencyId = 3
                }
            );
    }

//public DbSet<Lab0.Models.Agency> Agency { get; set; } = default!;
}