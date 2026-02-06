using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedalManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class forhome : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Bronze",
                table: "Athletes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gold",
                table: "Athletes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Silver",
                table: "Athletes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Athletes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bronze", "Gold", "Silver" },
                values: new object[] { 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Athletes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Bronze", "Gold", "Silver" },
                values: new object[] { 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Athletes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Bronze", "Gold", "Silver" },
                values: new object[] { 0, 0, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bronze",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "Gold",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "Silver",
                table: "Athletes");
        }
    }
}
