using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RteUluslararasiBasvuru.Api.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genel_Aday_Basvurulari",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    adayOgrenciID = table.Column<int>(type: "int", nullable: true),
                    askerlikDurumTipi = table.Column<int>(type: "int", nullable: true),
                    tecilTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    askerlikDairesi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    basvurulanYilID = table.Column<int>(type: "int", nullable: true),
                    basvurulanDonemID = table.Column<int>(type: "int", nullable: true),
                    aktaranKullanici = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aktarimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    basvuruSonucu = table.Column<int>(type: "int", nullable: true),
                    basvuruKabulEdildi = table.Column<bool>(type: "bit", nullable: true),
                    basvuruOnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    kayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true),
                    ogrenciID = table.Column<int>(type: "int", nullable: true),
                    aktaranKullaniciID = table.Column<int>(type: "int", nullable: true),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    redZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    basvuruTuru = table.Column<int>(type: "int", nullable: true),
                    iletisimAdres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    iletisimIl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    iletisimIlce = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    iletisimSabitTel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    iletisimCepTel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    iletisimEPosta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    liseUlke = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    liseSehir = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    liseAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    liseAlan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    liseMezuniyetTarih = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    turkceDuzeyi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hasMaviKart = table.Column<bool>(type: "bit", nullable: true),
                    ilanEdildi = table.Column<bool>(type: "bit", nullable: true),
                    liseNotSistemi = table.Column<int>(type: "int", nullable: true),
                    liseNot = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    iletisimUlke = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yerlestirmePuani = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    yerlesmeSekli = table.Column<int>(type: "int", nullable: true),
                    yerlesilenProgramID = table.Column<int>(type: "int", nullable: true),
                    yerlesmeSonucu = table.Column<bool>(type: "bit", nullable: true),
                    yerlestirmeAciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yerlestirmeSirasi = table.Column<int>(type: "int", nullable: true),
                    kabulMektubuID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    onlineKayitBelgeYukledi = table.Column<bool>(type: "bit", nullable: true),
                    onlineKayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    onlineBelgelerKabulEdildi = table.Column<bool>(type: "bit", nullable: true),
                    onlineBelgeOnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    yerlestirmePasif = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Aday_Basvurulari", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_Aday_Belgeler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    basvuruID = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true),
                    belgeTuruID = table.Column<int>(type: "int", nullable: true),
                    belgeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Puan = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    dosyaAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dosyaAdiTercume = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    basvuruIDGs = table.Column<int>(type: "int", nullable: true),
                    basvuruIDYg = table.Column<int>(type: "int", nullable: true),
                    basvuruIDLu = table.Column<int>(type: "int", nullable: true),
                    basvuruIDMezunLu = table.Column<int>(type: "int", nullable: true),
                    liseNotSistemi = table.Column<int>(type: "int", nullable: true),
                    basvuruIDMezunluID = table.Column<int>(type: "int", nullable: true),
                    capYapBasvuruID = table.Column<int>(type: "int", nullable: true),
                    basvuruIDYgGanoOnline = table.Column<int>(type: "int", nullable: true),
                    basvuruIDYgMerkeziOnline = table.Column<int>(type: "int", nullable: true),
                    belgeKodu = table.Column<int>(type: "int", nullable: true),
                    basvuruIDYosOnline = table.Column<int>(type: "int", nullable: true),
                    basvuruIDYgYurtDisiOnline = table.Column<int>(type: "int", nullable: true),
                    basvuruIDOnlineKayit = table.Column<int>(type: "int", nullable: true),
                    basvuruIDSosyalTranskript = table.Column<int>(type: "int", nullable: true),
                    dersIcerikleriWebAdresi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Aday_Belgeler", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_Aday_Tercihler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    basvuruID = table.Column<int>(type: "int", nullable: true),
                    basvurulanProgramID = table.Column<int>(type: "int", nullable: true),
                    basvuruSonucu = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true),
                    tercihSirasi = table.Column<int>(type: "int", nullable: true),
                    basariSonucSirasi = table.Column<int>(type: "int", nullable: true),
                    aktif = table.Column<bool>(type: "bit", nullable: true),
                    yerlesti = table.Column<bool>(type: "bit", nullable: true),
                    basvuruIDYosOy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_Aday_Tercihler", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Genel_AdayOgrenci",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tcKimlikNu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    resimUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    soyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ePosta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    uyrukID = table.Column<int>(type: "int", nullable: true),
                    kanGrubuID = table.Column<int>(type: "int", nullable: true),
                    pasaportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    anaAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    babaAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NCSeri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cinsiyetID = table.Column<int>(type: "int", nullable: true),
                    dogumYeri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NKOIL = table.Column<int>(type: "int", nullable: true),
                    NKOIlce = table.Column<int>(type: "int", nullable: true),
                    NKOMahKoy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NKOCiltNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NKOAileSiraNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NKOSiraNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NKOVerildigiYer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NKOVerilisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    kayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true),
                    unipaID = table.Column<int>(type: "int", nullable: true),
                    hasMaviKart = table.Column<bool>(type: "bit", nullable: true),
                    sinif = table.Column<int>(type: "int", nullable: true),
                    ikinciUyrukID = table.Column<int>(type: "int", nullable: true),
                    kvkkOnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    kvkkOnay = table.Column<bool>(type: "bit", nullable: true),
                    cepTel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cepTelOnay = table.Column<bool>(type: "bit", nullable: true),
                    hasAcenta = table.Column<bool>(type: "bit", nullable: true),
                    acentaAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozelOgrenci = table.Column<bool>(type: "bit", nullable: true),
                    belgeNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genel_AdayOgrenci", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Genel_Aday_Basvurulari");

            migrationBuilder.DropTable(
                name: "Genel_Aday_Belgeler");

            migrationBuilder.DropTable(
                name: "Genel_Aday_Tercihler");

            migrationBuilder.DropTable(
                name: "Genel_AdayOgrenci");
        }
    }
}
