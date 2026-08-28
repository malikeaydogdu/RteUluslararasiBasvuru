using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RteUluslararasiBasvuru.Api.Migrations
{
    /// <inheritdoc />
    public partial class LookupTablolariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genel_BelgeTurleri",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_BelgeTurleri", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_Cinsiyetler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Cinsiyetler", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_Programlar",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fakulteAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bolumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Programlar", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_Ulkeler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Ulkeler", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Genel_BelgeTurleri");

            migrationBuilder.DropTable(
                name: "Genel_Cinsiyetler");

            migrationBuilder.DropTable(
                name: "Genel_Programlar");

            migrationBuilder.DropTable(
                name: "Genel_Ulkeler");
        }
    }
}
