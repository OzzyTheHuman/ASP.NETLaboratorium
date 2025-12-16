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
                name: "Agencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agencies", x => x.Id);
                });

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
                    TourGuide = table.Column<string>(type: "TEXT", nullable: false),
                    AgencyId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Travels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Travels_Agencies_AgencyId",
                        column: x => x.AgencyId,
                        principalTable: "Agencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Agencies",
                columns: new[] { "Id", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "kontakt@trzynastiekain.pl", "Trzynaście Krain" },
                    { 2, "info@wedrowcy-swiata.pl", "Wędrowcy Świata" },
                    { 3, "biuro@przygoda-w-naturze.pl", "Przygoda w Naturze" },
                    { 4, "kontakt@eko-szlak.pl", "Eko-Szlak" },
                    { 5, "hello@podroze-marzen.pl", "Podróże Marzeń" }
                });

            migrationBuilder.InsertData(
                table: "Travels",
                columns: new[] { "Id", "AgencyId", "EndDate", "EndPlace", "Name", "Participants", "StartDate", "StartPlace", "TourGuide" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2025, 5, 7), "Zakopane", "Wiosenna podróż do Tatr", "Janek, Ania", new DateOnly(2025, 5, 1), "Kraków", "Marek" },
                    { 2, 1, new DateOnly(2025, 7, 25), "Ateny", "Letnia przygoda w Grecji", "Katarzyna, Adam", new DateOnly(2025, 7, 15), "Warszawa", "Julia" },
                    { 3, 2, new DateOnly(2025, 12, 20), "Edynburg", "Zimowy wypoczynek w Szkocji", "Marek, Ola, Piotr", new DateOnly(2025, 12, 10), "Gdańsk", "Anna" },
                    { 4, 3, new DateOnly(2025, 10, 12), "Rzym", "Jesienna eksploracja Włoch", "Kasia, Michał, Tomasz", new DateOnly(2025, 10, 5), "Poznań", "Ewa" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Travels_AgencyId",
                table: "Travels",
                column: "AgencyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Travels");

            migrationBuilder.DropTable(
                name: "Agencies");
        }
    }
}
