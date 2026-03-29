using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanatGalerisi.Migrations
{
    /// <inheritdoc />
    public partial class NullableSanatciDuzenlemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Eserler_Kategoriler_KategoriId",
                table: "Eserler");

            migrationBuilder.DropForeignKey(
                name: "FK_Eserler_Sanatcilar_SanatciId",
                table: "Eserler");

            migrationBuilder.AlterColumn<int>(
                name: "SanatciId",
                table: "Eserler",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "KategoriId",
                table: "Eserler",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Eserler_Kategoriler_KategoriId",
                table: "Eserler",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Eserler_Sanatcilar_SanatciId",
                table: "Eserler",
                column: "SanatciId",
                principalTable: "Sanatcilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Eserler_Kategoriler_KategoriId",
                table: "Eserler");

            migrationBuilder.DropForeignKey(
                name: "FK_Eserler_Sanatcilar_SanatciId",
                table: "Eserler");

            migrationBuilder.AlterColumn<int>(
                name: "SanatciId",
                table: "Eserler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "KategoriId",
                table: "Eserler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Eserler_Kategoriler_KategoriId",
                table: "Eserler",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Eserler_Sanatcilar_SanatciId",
                table: "Eserler",
                column: "SanatciId",
                principalTable: "Sanatcilar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
