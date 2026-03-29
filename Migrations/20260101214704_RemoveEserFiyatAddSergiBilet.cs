using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanatGalerisi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEserFiyatAddSergiBilet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fiyat",
                table: "Eserler");

            migrationBuilder.AddColumn<decimal>(
                name: "BiletFiyati",
                table: "Sergiler",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BiletFiyati",
                table: "Sergiler");

            migrationBuilder.AddColumn<decimal>(
                name: "Fiyat",
                table: "Eserler",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
