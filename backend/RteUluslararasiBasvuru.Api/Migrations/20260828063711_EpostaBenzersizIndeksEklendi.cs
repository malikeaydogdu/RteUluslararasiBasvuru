using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RteUluslararasiBasvuru.Api.Migrations
{
    /// <inheritdoc />
    public partial class EpostaBenzersizIndeksEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ePosta",
                table: "Genel_AdayOgrenci",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Genel_AdayOgrenci_ePosta",
                table: "Genel_AdayOgrenci",
                column: "ePosta",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Genel_AdayOgrenci_ePosta",
                table: "Genel_AdayOgrenci");

            migrationBuilder.AlterColumn<string>(
                name: "ePosta",
                table: "Genel_AdayOgrenci",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
