using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lab0.Migrations
{
    /// <inheritdoc />
    public partial class identityfix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "fec80835-e3c5-4e12-89a1-e93dd25c5db4", "6abf5116-b632-47f0-8784-5d8c53871fcf" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ceb86e75-8a3e-4d71-b05d-3204ee800345", "ef7d6bad-0062-4757-acbb-c05b0e6a6263" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ceb86e75-8a3e-4d71-b05d-3204ee800345");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fec80835-e3c5-4e12-89a1-e93dd25c5db4");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6abf5116-b632-47f0-8784-5d8c53871fcf");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ef7d6bad-0062-4757-acbb-c05b0e6a6263");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1b7902db-3824-4544-8190-9c733ca6bf69", "1b7902db-3824-4544-8190-9c733ca6bf69", "user", "USER" },
                    { "975ebe1e-1774-45dc-a1a5-bf8a31f9241c", "975ebe1e-1774-45dc-a1a5-bf8a31f9241c", "admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "5d68410e-9517-4813-83a2-c1b58fc718f3", 0, "40e18119-1072-4d3c-b2d9-194cf51467d8", "admin@example.com", true, false, null, "ADMIN@EXAMPLE.COM", "GRZEGORZ", "AQAAAAIAAYagAAAAEFitAE6RpwKJ5UvUXeqzULXUmfA6TXh5PXy2STdJUkmWZkdkA9PRXSPqg98D0Ex3Wg==", null, false, "c6244039-a6bc-4180-8be0-9e8e0d8e9f56", false, "Grzegorz" },
                    { "720875c4-9ac0-4268-b760-cfab62944dd9", 0, "c717c3c1-d992-46b1-9d7b-3bb9209da017", "user@example.com", true, false, null, "USER@EXAMPLE.COM", "KAROLINA", "AQAAAAIAAYagAAAAEIkJyaAZW0O933O4yJBqdMGcCpega4ByQLizUmhUp8MB713rKx21p2UC/WD8vYxijw==", null, false, "25cbd3ce-b863-4a83-a9a1-d6843d9dad12", false, "Karolina" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "975ebe1e-1774-45dc-a1a5-bf8a31f9241c", "5d68410e-9517-4813-83a2-c1b58fc718f3" },
                    { "1b7902db-3824-4544-8190-9c733ca6bf69", "720875c4-9ac0-4268-b760-cfab62944dd9" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "975ebe1e-1774-45dc-a1a5-bf8a31f9241c", "5d68410e-9517-4813-83a2-c1b58fc718f3" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1b7902db-3824-4544-8190-9c733ca6bf69", "720875c4-9ac0-4268-b760-cfab62944dd9" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1b7902db-3824-4544-8190-9c733ca6bf69");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "975ebe1e-1774-45dc-a1a5-bf8a31f9241c");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5d68410e-9517-4813-83a2-c1b58fc718f3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "720875c4-9ac0-4268-b760-cfab62944dd9");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ceb86e75-8a3e-4d71-b05d-3204ee800345", "ceb86e75-8a3e-4d71-b05d-3204ee800345", "admin", "ADMIN" },
                    { "fec80835-e3c5-4e12-89a1-e93dd25c5db4", "fec80835-e3c5-4e12-89a1-e93dd25c5db4", "user", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "6abf5116-b632-47f0-8784-5d8c53871fcf", 0, "bf5f4ff6-148c-4cc7-8745-1ddb0f84e0df", "user@example.com", true, false, null, "USER@EXAMPLE.COM", "KAROLINA", "AQAAAAIAAYagAAAAEICtBkfTJfXB+JWMb7WS0GHHSEbD9l3kVWTZzW5SUXBFnA1v8+1WWEXS30gs/1hl6w==", null, false, "3a3fdfb1-a76e-4af3-93c5-eca8e3c34403", false, "karolina" },
                    { "ef7d6bad-0062-4757-acbb-c05b0e6a6263", 0, "e044141d-ac59-4ed6-b8cf-d75064b4d996", "admin@example.com", true, false, null, "ADMIN@EXAMPLE.COM", "GRZEGORZ", "AQAAAAIAAYagAAAAELnxLEWF57W3wGeFSVW0lbS57IEvQCRmSipbNJywOD8ITXX0mE5EZGRoPFeDY3ltdg==", null, false, "50d370b2-b065-445c-b6ea-a2bf7917db12", false, "grzegorz" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "fec80835-e3c5-4e12-89a1-e93dd25c5db4", "6abf5116-b632-47f0-8784-5d8c53871fcf" },
                    { "ceb86e75-8a3e-4d71-b05d-3204ee800345", "ef7d6bad-0062-4757-acbb-c05b0e6a6263" }
                });
        }
    }
}
