using Microsoft.EntityFrameworkCore;
using Lab0.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Lab0.Models;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Travel> Travels { get; set; }
    public DbSet<Agency> Agencies { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Travel-gr1.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        string ADMIN_ID = Guid.NewGuid().ToString();
        string ROLE_ADMIN_ID = Guid.NewGuid().ToString();
        
        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Name = "admin",
            NormalizedName = "ADMIN",
            Id = ROLE_ADMIN_ID,
            ConcurrencyStamp = ROLE_ADMIN_ID
        });
        
        var admin = new IdentityUser
        {
            Id = ADMIN_ID,
            Email = "admin@example.com",
            EmailConfirmed = true,
            UserName = "Grzegorz",
            NormalizedUserName = "GRZEGORZ",
            NormalizedEmail = "ADMIN@EXAMPLE.COM"
        };
        
        PasswordHasher<IdentityUser> ph = new PasswordHasher<IdentityUser>();
        admin.PasswordHash = ph.HashPassword(admin, "admin1234");
        modelBuilder.Entity<IdentityUser>().HasData(admin);
        
        modelBuilder.Entity<IdentityUserRole<string>>()
            .HasData(new IdentityUserRole<string>
            {
                RoleId = ROLE_ADMIN_ID,
                UserId = ADMIN_ID
            });

        string USER_ID = Guid.NewGuid().ToString();
        string ROLE_USER_ID = Guid.NewGuid().ToString();
        
        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Name = "user",
            NormalizedName = "USER",
            Id = ROLE_USER_ID,
            ConcurrencyStamp = ROLE_USER_ID
        });

        var user = new IdentityUser
        {
            Id = USER_ID,
            Email = "user@example.com",
            EmailConfirmed = true,
            UserName = "Karolina",
            NormalizedUserName = "KAROLINA",
            NormalizedEmail = "USER@EXAMPLE.COM"
        };
        
        user.PasswordHash = ph.HashPassword(user, "user1234");
        modelBuilder.Entity<IdentityUser>().HasData(user);
        
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
        {
            RoleId = ROLE_USER_ID,
            UserId = USER_ID
        });
        
        modelBuilder.Entity<Agency>()
            .HasData(
                new Agency()
                {
                    Id = 1,
                    Name = "Trzynaście Krain",
                    Email = "kontakt@trzynasciekrain.pl",
                    Slogan = "Więcej niż podróż – to opowieść."
                },
                new Agency()
                {
                    Id = 2,
                    Name = "Wędrowcy Świata",
                    Email = "info@wedrowcy-swiata.pl",
                    Slogan = "Twój paszport do przygody."
                },
                new Agency()
                {
                    Id = 3,
                    Name = "Przygoda w Naturze",
                    Email = "biuro@przygoda-w-naturze.pl",
                    Slogan = "Żyj w rytmie natury."
                },
                new Agency()
                {
                    Id = 4,
                    Name = "Eko-Szlak",
                    Email = "kontakt@eko-szlak.pl",
                    Slogan = "Podróżuj odpowiedzialnie, odkrywaj świadomie."
                },
                new Agency()
                {
                    Id = 5,
                    Name = "Podróże Marzeń",
                    Email = "hello@podroze-marzen.pl",
                    Slogan = "Rzeczywistość piękniejsza od snów."
                },
                new Agency()
                {
                    Id = 6,
                    Name = "Odkrywcy Nieznanego",
                    Email = "kontakt@odkrywcy-nieznanego.pl",
                    Slogan = "Tam, gdzie kończą się mapy."
                },
                new Agency()
                {
                    Id = 7,
                    Name = "Rajskie Wczasy",
                    Email = "info@rajskie-wczasy.pl",
                    Slogan = "Twój kawałek nieba na Ziemi."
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
                },
                new Travel()
                {
                    Id = 5,
                    Name = "Tajemnice Islandii i zorza polarna",
                    StartDate = new DateOnly(2025, 11, 5),
                    EndDate = new DateOnly(2025, 11, 12),
                    StartPlace = "Warszawa",
                    EndPlace = "Reykjavik",
                    Participants = "Karol, Monika, Robert",
                    TourGuide = "Krzysztof",
                    AgencyId = 6
                },
                new Travel()
                {
                    Id = 6,
                    Name = "Szlakiem winnic Toskanii",
                    StartDate = new DateOnly(2025, 9, 10),
                    EndDate = new DateOnly(2025, 9, 17),
                    StartPlace = "Wrocław",
                    EndPlace = "Florencja",
                    Participants = "Alicja, Beata",
                    TourGuide = "Giovanni",
                    AgencyId = 5
                },
                new Travel()
                {
                    Id = 7,
                    Name = "Wędrówka po dżungli Amazońskiej",
                    StartDate = new DateOnly(2026, 2, 1),
                    EndDate = new DateOnly(2026, 2, 15),
                    StartPlace = "Lizbona",
                    EndPlace = "Manaus",
                    Participants = "Piotr, Paweł, Łukasz, Dominik",
                    TourGuide = "Ricardo",
                    AgencyId = 6
                },
                new Travel()
                {
                    Id = 8,
                    Name = "Rowerem wzdłuż Dunaju",
                    StartDate = new DateOnly(2025, 6, 20),
                    EndDate = new DateOnly(2025, 6, 28),
                    StartPlace = "Wiedeń",
                    EndPlace = "Budapeszt",
                    Participants = "Rodzina Nowaków",
                    TourGuide = "Hanna",
                    AgencyId = 4
                },
                new Travel()
                {
                    Id = 9,
                    Name = "Japonia w czasie kwitnienia wiśni",
                    StartDate = new DateOnly(2026, 3, 25),
                    EndDate = new DateOnly(2026, 4, 5),
                    StartPlace = "Warszawa",
                    EndPlace = "Tokio",
                    Participants = "Magda, Jacek",
                    TourGuide = "Akira",
                    AgencyId = 2
                },
                new Travel()
                {
                    Id = 10,
                    Name = "Relaks na Malediwach",
                    StartDate = new DateOnly(2025, 12, 27),
                    EndDate = new DateOnly(2026, 1, 5),
                    StartPlace = "Dubaj",
                    EndPlace = "Male",
                    Participants = "Nowożeńcy",
                    TourGuide = "Obsługa hotelowa",
                    AgencyId = 7
                },
                new Travel()
                {
                    Id = 11,
                    Name = "Mistyczne Indie i Nepal",
                    StartDate = new DateOnly(2025, 10, 15),
                    EndDate = new DateOnly(2025, 10, 30),
                    StartPlace = "Warszawa",
                    EndPlace = "Katmandu",
                    Participants = "Grupa Joga Polska",
                    TourGuide = "Shanti",
                    AgencyId = 2
                },
                new Travel()
                {
                    Id = 12,
                    Name = "Norweskie fiordy promem",
                    StartDate = new DateOnly(2025, 8, 5),
                    EndDate = new DateOnly(2025, 8, 12),
                    StartPlace = "Gdańsk",
                    EndPlace = "Bergen",
                    Participants = "Tomasz z synem",
                    TourGuide = "Olaf",
                    AgencyId = 3
                },
                new Travel()
                {
                    Id = 13,
                    Name = "Wspinaczka na Kilimandżaro",
                    StartDate = new DateOnly(2026, 1, 10),
                    EndDate = new DateOnly(2026, 1, 20),
                    StartPlace = "Berlin",
                    EndPlace = "Moshi",
                    Participants = "Michał, Bartek",
                    TourGuide = "David",
                    AgencyId = 6
                },
                new Travel()
                {
                    Id = 14,
                    Name = "Australijski Outback",
                    StartDate = new DateOnly(2026, 11, 1),
                    EndDate = new DateOnly(2026, 11, 21),
                    StartPlace = "Sydney",
                    EndPlace = "Alice Springs",
                    Participants = "Kasia, Wojtek, Zosia",
                    TourGuide = "Steve",
                    AgencyId = 2
                },
                new Travel()
                {
                    Id = 15,
                    Name = "Szlakiem Bieszczadzkich Aniołów",
                    StartDate = new DateOnly(2025, 9, 20),
                    EndDate = new DateOnly(2025, 9, 27),
                    StartPlace = "Rzeszów",
                    EndPlace = "Ustrzyki Górne",
                    Participants = "Grupa studencka",
                    TourGuide = "Wojtek",
                    AgencyId = 4
                },
                new Travel()
                {
                    Id = 16,
                    Name = "Słoneczna Dominikana All Inclusive",
                    StartDate = new DateOnly(2026, 2, 10),
                    EndDate = new DateOnly(2026, 2, 24),
                    StartPlace = "Warszawa",
                    EndPlace = "Punta Cana",
                    Participants = "Marek, Ewa, dzieci",
                    TourGuide = "Rezydent Carlos",
                    AgencyId = 7
                },
                new Travel()
                {
                    Id = 17,
                    Name = "Roadtrip po zachodnim wybrzeżu USA",
                    StartDate = new DateOnly(2025, 8, 1),
                    EndDate = new DateOnly(2025, 8, 21),
                    StartPlace = "Los Angeles",
                    EndPlace = "San Francisco",
                    Participants = "Ekipa z pracy",
                    TourGuide = "John",
                    AgencyId = 5
                },
                new Travel()
                {
                    Id = 18,
                    Name = "Weekend majowy w Pradze",
                    StartDate = new DateOnly(2025, 5, 1),
                    EndDate = new DateOnly(2025, 5, 4),
                    StartPlace = "Wrocław",
                    EndPlace = "Praga",
                    Participants = "Ania, Tomek",
                    TourGuide = "Pavel",
                    AgencyId = 1
                },
                new Travel()
                {
                    Id = 19,
                    Name = "Spływ kajakowy Czarną Hańczą",
                    StartDate = new DateOnly(2025, 7, 5),
                    EndDate = new DateOnly(2025, 7, 12),
                    StartPlace = "Suwałki",
                    EndPlace = "Augustów",
                    Participants = "Harcerze",
                    TourGuide = "Druh Boruch",
                    AgencyId = 4
                },
                new Travel()
                {
                    Id = 20,
                    Name = "Zanzibar - Wyspa Przypraw",
                    StartDate = new DateOnly(2025, 11, 15),
                    EndDate = new DateOnly(2025, 11, 25),
                    StartPlace = "Kraków",
                    EndPlace = "Stone Town",
                    Participants = "Klaudia, Sebastian",
                    TourGuide = "Amina",
                    AgencyId = 7
                },
                new Travel()
                {
                    Id = 21,
                    Name = "Alpejskie szczyty Słowenii",
                    StartDate = new DateOnly(2025, 6, 15),
                    EndDate = new DateOnly(2025, 6, 22),
                    StartPlace = "Katowice",
                    EndPlace = "Bled",
                    Participants = "Klub Wysokogórski",
                    TourGuide = "Janusz",
                    AgencyId = 3
                },
                new Travel()
                {
                    Id = 22,
                    Name = "Romantyczny Paryż nocą",
                    StartDate = new DateOnly(2026, 2, 13),
                    EndDate = new DateOnly(2026, 2, 16),
                    StartPlace = "Poznań",
                    EndPlace = "Paryż",
                    Participants = "Zakochani",
                    TourGuide = "Pierre",
                    AgencyId = 5
                },
                new Travel()
                {
                    Id = 23,
                    Name = "Tajemnicza Transylwania",
                    StartDate = new DateOnly(2025, 10, 28),
                    EndDate = new DateOnly(2025, 11, 2),
                    StartPlace = "Lublin",
                    EndPlace = "Braszów",
                    Participants = "Grupa fotograficzna",
                    TourGuide = "Vlad",
                    AgencyId = 1
                },
                new Travel()
                {
                    Id = 24,
                    Name = "Obserwacja ptaków nad Biebrzą",
                    StartDate = new DateOnly(2025, 4, 20),
                    EndDate = new DateOnly(2025, 4, 25),
                    StartPlace = "Białystok",
                    EndPlace = "Goniądz",
                    Participants = "Ornitolodzy amatorzy",
                    TourGuide = "Leśniczy Zdzisław",
                    AgencyId = 4
                },
                new Travel()
                {
                    Id = 25,
                    Name = "Skarby Inków - Peru",
                    StartDate = new DateOnly(2026, 6, 1),
                    EndDate = new DateOnly(2026, 6, 14),
                    StartPlace = "Warszawa",
                    EndPlace = "Cusco",
                    Participants = "Marta, Szymon",
                    TourGuide = "Alejandro",
                    AgencyId = 6
                },
                new Travel()
                {
                    Id = 26,
                    Name = "Weekend w Barcelonie",
                    StartDate = new DateOnly(2026, 5, 15),
                    EndDate = new DateOnly(2026, 5, 18),
                    StartPlace = "Kraków",
                    EndPlace = "Barcelona",
                    Participants = "Grupa przyjaciółek",
                    TourGuide = "Isabella",
                    AgencyId = 5
                },
                new Travel()
                {
                    Id = 27,
                    Name = "Zimowe szaleństwo w Tyrolu",
                    StartDate = new DateOnly(2026, 1, 15),
                    EndDate = new DateOnly(2026, 1, 22),
                    StartPlace = "Katowice",
                    EndPlace = "Innsbruck",
                    Participants = "Klub narciarski",
                    TourGuide = "Hans",
                    AgencyId = 2
                },
                new Travel()
                {
                    Id = 28,
                    Name = "Rejs po Wielkich Jeziorach Mazurskich",
                    StartDate = new DateOnly(2025, 7, 20),
                    EndDate = new DateOnly(2025, 7, 27),
                    StartPlace = "Giżycko",
                    EndPlace = "Mikołajki",
                    Participants = "Rodzina Kowalskich",
                    TourGuide = "Bosman Zygmunt",
                    AgencyId = 1
                },
                new Travel()
                {
                    Id = 29,
                    Name = "Słoneczna Dalmacja",
                    StartDate = new DateOnly(2025, 8, 10),
                    EndDate = new DateOnly(2025, 8, 17),
                    StartPlace = "Warszawa",
                    EndPlace = "Split",
                    Participants = "Jan, Maria, pies Reks",
                    TourGuide = "Marko",
                    AgencyId = 7
                },
                new Travel()
                {
                    Id = 30,
                    Name = "Trekking w Górach Stołowych",
                    StartDate = new DateOnly(2025, 9, 5),
                    EndDate = new DateOnly(2025, 9, 8),
                    StartPlace = "Wrocław",
                    EndPlace = "Kudowa-Zdrój",
                    Participants = "Klasa 3B",
                    TourGuide = "Pani od Geografii",
                    AgencyId = 3
                }
            );
    }

//public DbSet<Lab0.Models.Agency> Agency { get; set; } = default!;
}