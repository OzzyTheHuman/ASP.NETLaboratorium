using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lab0.Migrations
{
    /// <inheritdoc />
    public partial class NewObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Agencies",
                columns: new[] { "Id", "Email", "Name" },
                values: new object[,]
                {
                    { 6, "kontakt@odkrywcy-nieznanego.pl", "Odkrywcy Nieznanego" },
                    { 7, "info@rajskie-wczasy.pl", "Rajskie Wczasy" }
                });

            migrationBuilder.InsertData(
                table: "Travels",
                columns: new[] { "Id", "AgencyId", "EndDate", "EndPlace", "Name", "Participants", "StartDate", "StartPlace", "TourGuide" },
                values: new object[,]
                {
                    { 6, 5, new DateOnly(2025, 9, 17), "Florencja", "Szlakiem winnic Toskanii", "Alicja, Beata", new DateOnly(2025, 9, 10), "Wrocław", "Giovanni" },
                    { 8, 4, new DateOnly(2025, 6, 28), "Budapeszt", "Rowerem wzdłuż Dunaju", "Rodzina Nowaków", new DateOnly(2025, 6, 20), "Wiedeń", "Hanna" },
                    { 9, 2, new DateOnly(2026, 4, 5), "Tokio", "Japonia w czasie kwitnienia wiśni", "Magda, Jacek", new DateOnly(2026, 3, 25), "Warszawa", "Akira" },
                    { 11, 2, new DateOnly(2025, 10, 30), "Katmandu", "Mistyczne Indie i Nepal", "Grupa Joga Polska", new DateOnly(2025, 10, 15), "Warszawa", "Shanti" },
                    { 12, 3, new DateOnly(2025, 8, 12), "Bergen", "Norweskie fiordy promem", "Tomasz z synem", new DateOnly(2025, 8, 5), "Gdańsk", "Olaf" },
                    { 14, 2, new DateOnly(2026, 11, 21), "Alice Springs", "Australijski Outback", "Kasia, Wojtek, Zosia", new DateOnly(2026, 11, 1), "Sydney", "Steve" },
                    { 15, 4, new DateOnly(2025, 9, 27), "Ustrzyki Górne", "Szlakiem Bieszczadzkich Aniołów", "Grupa studencka", new DateOnly(2025, 9, 20), "Rzeszów", "Wojtek" },
                    { 17, 5, new DateOnly(2025, 8, 21), "San Francisco", "Roadtrip po zachodnim wybrzeżu USA", "Ekipa z pracy", new DateOnly(2025, 8, 1), "Los Angeles", "John" },
                    { 18, 1, new DateOnly(2025, 5, 4), "Praga", "Weekend majowy w Pradze", "Ania, Tomek", new DateOnly(2025, 5, 1), "Wrocław", "Pavel" },
                    { 19, 4, new DateOnly(2025, 7, 12), "Augustów", "Spływ kajakowy Czarną Hańczą", "Harcerze", new DateOnly(2025, 7, 5), "Suwałki", "Druh Boruch" },
                    { 21, 3, new DateOnly(2025, 6, 22), "Bled", "Alpejskie szczyty Słowenii", "Klub Wysokogórski", new DateOnly(2025, 6, 15), "Katowice", "Janusz" },
                    { 22, 5, new DateOnly(2026, 2, 16), "Paryż", "Romantyczny Paryż nocą", "Zakochani", new DateOnly(2026, 2, 13), "Poznań", "Pierre" },
                    { 23, 1, new DateOnly(2025, 11, 2), "Braszów", "Tajemnicza Transylwania", "Grupa fotograficzna", new DateOnly(2025, 10, 28), "Lublin", "Vlad" },
                    { 24, 4, new DateOnly(2025, 4, 25), "Goniądz", "Obserwacja ptaków nad Biebrzą", "Ornitolodzy amatorzy", new DateOnly(2025, 4, 20), "Białystok", "Leśniczy Zdzisław" },
                    { 26, 5, new DateOnly(2026, 5, 18), "Barcelona", "Weekend w Barcelonie", "Grupa przyjaciółek", new DateOnly(2026, 5, 15), "Kraków", "Isabella" },
                    { 27, 2, new DateOnly(2026, 1, 22), "Innsbruck", "Zimowe szaleństwo w Tyrolu", "Klub narciarski", new DateOnly(2026, 1, 15), "Katowice", "Hans" },
                    { 28, 1, new DateOnly(2025, 7, 27), "Mikołajki", "Rejs po Wielkich Jeziorach Mazurskich", "Rodzina Kowalskich", new DateOnly(2025, 7, 20), "Giżycko", "Bosman Zygmunt" },
                    { 30, 3, new DateOnly(2025, 9, 8), "Kudowa-Zdrój", "Trekking w Górach Stołowych", "Klasa 3B", new DateOnly(2025, 9, 5), "Wrocław", "Pani od Geografii" },
                    { 5, 6, new DateOnly(2025, 11, 12), "Reykjavik", "Tajemnice Islandii i zorza polarna", "Karol, Monika, Robert", new DateOnly(2025, 11, 5), "Warszawa", "Krzysztof" },
                    { 7, 6, new DateOnly(2026, 2, 15), "Manaus", "Wędrówka po dżungli Amazońskiej", "Piotr, Paweł, Łukasz, Dominik", new DateOnly(2026, 2, 1), "Lizbona", "Ricardo" },
                    { 10, 7, new DateOnly(2026, 1, 5), "Male", "Relaks na Malediwach", "Nowożeńcy", new DateOnly(2025, 12, 27), "Dubaj", "Obsługa hotelowa" },
                    { 13, 6, new DateOnly(2026, 1, 20), "Moshi", "Wspinaczka na Kilimandżaro", "Michał, Bartek", new DateOnly(2026, 1, 10), "Berlin", "David" },
                    { 16, 7, new DateOnly(2026, 2, 24), "Punta Cana", "Słoneczna Dominikana All Inclusive", "Marek, Ewa, dzieci", new DateOnly(2026, 2, 10), "Warszawa", "Rezydent Carlos" },
                    { 20, 7, new DateOnly(2025, 11, 25), "Stone Town", "Zanzibar - Wyspa Przypraw", "Klaudia, Sebastian", new DateOnly(2025, 11, 15), "Kraków", "Amina" },
                    { 25, 6, new DateOnly(2026, 6, 14), "Cusco", "Skarby Inków - Peru", "Marta, Szymon", new DateOnly(2026, 6, 1), "Warszawa", "Alejandro" },
                    { 29, 7, new DateOnly(2025, 8, 17), "Split", "Słoneczna Dalmacja", "Jan, Maria, pies Reks", new DateOnly(2025, 8, 10), "Warszawa", "Marko" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Agencies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Agencies",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
