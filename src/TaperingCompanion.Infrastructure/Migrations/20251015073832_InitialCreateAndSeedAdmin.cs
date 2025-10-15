using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaperingCompanion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateAndSeedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Role", "Username" },
                values: new object[] { new Guid("b28ba74c-dd34-41ad-82d1-8a7f251a58b5"), new DateTime(2025, 10, 15, 7, 38, 31, 882, DateTimeKind.Utc).AddTicks(6021), "AQAAAAIAAYagAAAAEHzZ0BKpbEKujHwPFd9aBfXNeUkuiIUdFetLLqzVBR/siO84dJzKDj6psVW6gaZ4OQ==", "Admin", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
