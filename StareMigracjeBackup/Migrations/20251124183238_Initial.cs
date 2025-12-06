using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lab0.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Travels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    StartPlace = table.Column<string>(type: "TEXT", nullable: false),
                    EndPlace = table.Column<string>(type: "TEXT", nullable: false),
                    Participants = table.Column<string>(type: "TEXT", nullable: false),
                    TourGuide = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Travels", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Travels",
                columns: new[] { "Id", "EndDate", "EndPlace", "Name", "Participants", "StartDate", "StartPlace", "TourGuide" },
                values: new object[,]
                {
                    { 1, new DateOnly(2025, 5, 7), "Zakopane", "Wiosenna podróż do Tatr", "Janek, Ania", new DateOnly(2025, 5, 1), "Kraków", "Marek" },
                    { 2, new DateOnly(2025, 7, 25), "Ateny", "Letnia przygoda w Grecji", "Katarzyna, Adam", new DateOnly(2025, 7, 15), "Warszawa", "Julia" },
                    { 3, new DateOnly(2025, 12, 20), "Edynburg", "Zimowy wypoczynek w Szkocji", "Marek, Ola, Piotr", new DateOnly(2025, 12, 10), "Gdańsk", "Anna" },
                    { 4, new DateOnly(2025, 10, 12), "Rzym", "Jesienna eksploracja Włoch", "Kasia, Michał, Tomasz", new DateOnly(2025, 10, 5), "Poznań", "Ewa" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Travels");
        }
    }
}
