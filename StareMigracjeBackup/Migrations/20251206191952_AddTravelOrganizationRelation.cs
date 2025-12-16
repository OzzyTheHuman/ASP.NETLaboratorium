using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab0.Migrations
{
    /// <inheritdoc />
    public partial class AddTravelOrganizationRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrganizationId",
                table: "Travels",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrganizationId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrganizationId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrganizationId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Travels",
                keyColumn: "Id",
                keyValue: 4,
                column: "OrganizationId",
                value: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Travels_OrganizationId",
                table: "Travels",
                column: "OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Travels_Organization_OrganizationId",
                table: "Travels",
                column: "OrganizationId",
                principalTable: "Agency",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Travels_Organization_OrganizationId",
                table: "Travels");

            migrationBuilder.DropIndex(
                name: "IX_Travels_OrganizationId",
                table: "Travels");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "Travels");
        }
    }
}
