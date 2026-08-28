using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RteUluslararasiBasvuru.Api.Data;
using RteUluslararasiBasvuru.Api.Dtos;
using RteUluslararasiBasvuru.Api.Models;
using RteUluslararasiBasvuru.Api.Services;

namespace RteUluslararasiBasvuru.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BasvuruController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly LookupService _lookup;

        private const int MaxTercihSayisi = 4;
        private const long MaxDosyaBoyutuBayt = 10_000_000;

        private static readonly string[] IzinliFotografUzantilari = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly string[] IzinliBelgeUzantilari = { ".pdf", ".jpg", ".jpeg", ".png" };

        // ASKERLİK DURUMU KODLAMASI (uygulama içi sabit kural, dokümante edilmiştir):
        // 1 = Yapıldı, 2 = Muaf, 3 = Tecilli, 4 = Yapılmadı
        // NOT: Eğer sizin sisteminizde bu alan için zaten farklı bir kod tablosu/ID
        // eşlemesi varsa (ör. başka bir modülde kullanılan), bu sözlüğü onunla eşleşecek
        // şekilde güncelleyin.
        private static readonly Dictionary<string, int> AskerlikDurumKodlari = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Yapıldı", 1 },
            { "Muaf", 2 },
            { "Tecilli", 3 },
            { "Yapılmadı", 4 }
        };

        public BasvuruController(AppDbContext context, IWebHostEnvironment env, LookupService lookup)
        {
            _context = context;
            _env = env;
            _lookup = lookup;
        }

        private int? GetOturumAcanAdayId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out var id) ? id : (int?)null;
        }

        // ================================================================
        // YENİ BAŞVURU OLUŞTURMA
        // ================================================================
        [HttpPost("olustur")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> BasvuruOlustur([FromForm] BasvuruSubmitDto dto)
        {
            try
            {
                var oturumAdayId = GetOturumAcanAdayId();
                if (oturumAdayId == null)
                    return Unauthorized(new { message = "Oturum bilgisi geçersiz." });

                // ---- 1. Zorunlu alan kontrolü ----
                if (string.IsNullOrWhiteSpace(dto.tcKimlikNu) && string.IsNullOrWhiteSpace(dto.pasaportNo))
                    return BadRequest(new { message = "TC Kimlik No veya Pasaport No zorunludur." });

                var epostaGercek = !string.IsNullOrWhiteSpace(dto.iletisimEPosta) ? dto.iletisimEPosta : dto.ePosta;
                if (string.IsNullOrWhiteSpace(epostaGercek))
                    return BadRequest(new { message = "E-Posta adresi zorunludur." });

                // ---- YENİ: KVKK onayı olmadan başvuru KABUL EDİLMEZ ----
                if (!dto.kvkkOnay)
                    return BadRequest(new { message = "Başvurunuzu tamamlamak için KVKK Aydınlatma Metni'ni onaylamanız zorunludur." });

                // ---- 2. Tercih listesini hazırla ----
                var tercihSatirlari = BuildTercihSatirlari(dto);
                if (tercihSatirlari.Count == 0)
                    return BadRequest(new { message = "En az bir program tercihi yapılmalıdır." });
                if (tercihSatirlari.Count > MaxTercihSayisi)
                    return BadRequest(new { message = $"En fazla {MaxTercihSayisi} tercih yapabilirsiniz." });

                // ---- 3. Lookup ID'leri ----
                var uyrukId = await _lookup.UlkeIdGetirVeyaOlusturAsync(dto.uyrukAdi);
                var ikinciUyrukId = await _lookup.UlkeIdGetirVeyaOlusturAsync(dto.ikinciUyrukAdi);
                var cinsiyetId = await _lookup.CinsiyetIdGetirVeyaOlusturAsync(dto.cinsiyetAdi);

                // ---- 4. Aday öğrenci kaydını güncelle ----
                var aday = await _context.Genel_AdayOgrenci.FindAsync(oturumAdayId.Value);
                if (aday == null)
                    return Unauthorized(new { message = "Oturum sahibi öğrenci bulunamadı." });

                aday.tcKimlikNu = dto.tcKimlikNu;
                aday.pasaportNo = dto.pasaportNo;
                aday.anaAdi = dto.anaAdi;
                aday.babaAdi = dto.babaAdi;
                aday.dogumYeri = dto.dogumYeri;
                aday.dogumTarihi = dto.dogumTarihi;
                aday.hasMaviKart = dto.hasMaviKart;
                aday.hasAcenta = dto.hasAcenta;
                aday.acentaAdi = dto.acentaAdi;
                aday.cinsiyetID = cinsiyetId;
                aday.uyrukID = uyrukId;
                aday.ikinciUyrukID = ikinciUyrukId;
                aday.cepTel = dto.iletisimCepTel;
                aday.belgeNo = aday.ID.ToString("D6");
                aday.status = true;

                // YENİ: KVKK onayı ve onay zamanı gerçek veriyle dolduruluyor
                aday.kvkkOnay = dto.kvkkOnay;
                aday.kvkkOnayTarihi = dto.kvkkOnay ? DateTime.Now : (DateTime?)null;

                if (dto.fotograf != null && dto.fotograf.Length > 0)
                {
                    aday.resimUrl = await DosyaKaydet(dto.fotograf, "fotograflar", aday.guid.ToString(), IzinliFotografUzantilari);
                }

                // ---- 5. Yıl / Dönem ----
                var simdi = DateTime.Now;
                var basvurulanYil = simdi.Year;
                var basvurulanDonem = (simdi.Month >= 8 || simdi.Month <= 1) ? 1 : 2;

                // ---- YENİ: Askerlik bilgisi kodlama ----
                int? askerlikDurumKodu = null;
                if (!string.IsNullOrWhiteSpace(dto.askerlikDurumu) &&
                    AskerlikDurumKodlari.TryGetValue(dto.askerlikDurumu.Trim(), out var kod))
                {
                    askerlikDurumKodu = kod;
                }

                // ---- 6. Başvuru kaydı ----
                var yeniBasvuru = new Genel_Aday_Basvurulari
                {
                    GUID = Guid.NewGuid(),
                    adayOgrenciID = oturumAdayId.Value,
                    ogrenciID = oturumAdayId.Value,

                    basvurulanYilID = basvurulanYil,
                    basvurulanDonemID = basvurulanDonem,

                    kayitTarihi = simdi,
                    basvuruTuru = 1,
                    status = true,

                    // YENİ: Askerlik bilgileri gerçek formdan doldu
                    askerlikDurumTipi = askerlikDurumKodu,
                    tecilTarihi = dto.tecilTarihi,
                    askerlikDairesi = dto.askerlikDairesi,

                    iletisimAdres = dto.iletisimAdres,
                    iletisimIl = dto.iletisimIl,
                    iletisimIlce = dto.iletisimIlce,
                    iletisimSabitTel = dto.iletisimSabitTel,
                    iletisimCepTel = dto.iletisimCepTel,
                    iletisimEPosta = epostaGercek,
                    iletisimUlke = dto.iletisimUlke,

                    liseAdi = dto.liseAdi,
                    liseAlan = dto.liseAlan,
                    liseUlke = dto.liseUlke,
                    liseSehir = dto.liseSehir,
                    liseNotSistemi = dto.liseNotSistemi,
                    liseNot = dto.liseNot,
                    liseMezuniyetTarih = dto.liseMezuniyetTarih,

                    hasMaviKart = dto.hasMaviKart,

                    aciklama = BuildAciklama(dto, tercihSatirlari)
                };

                _context.Genel_Aday_Basvurulari.Add(yeniBasvuru);
                await _context.SaveChangesAsync();

                // ---- 7. Tercih kayıtları ----
                for (int i = 0; i < tercihSatirlari.Count; i++)
                {
                    var (fakulte, bolum) = tercihSatirlari[i];
                    var programId = await _lookup.ProgramIdGetirVeyaOlusturAsync(fakulte, bolum);

                    _context.Genel_Aday_Tercihler.Add(new Genel_Aday_Tercihler
                    {
                        GUID = Guid.NewGuid(),
                        basvuruID = yeniBasvuru.ID,
                        basvurulanProgramID = programId,
                        tercihSirasi = i + 1,
                        aktif = true,
                        status = true
                    });
                }

                // ---- 8. Belge kayıtları ----
                if (dto.belgeler != null && dto.belgeler.Any())
                {
                    var enSonBelgeKodu = await _context.Genel_Aday_Belgeler
                        .MaxAsync(x => (int?)x.belgeKodu) ?? 0;

                    for (int i = 0; i < dto.belgeler.Count; i++)
                    {
                        var dosya = dto.belgeler[i];
                        if (dosya == null || dosya.Length == 0) continue;

                        var belgeTuruAdi = (dto.belgeTurleri != null && i < dto.belgeTurleri.Count)
                            ? dto.belgeTurleri[i]
                            : null;

                        decimal? belgePuani = null;
                        if (dto.belgePuanlari != null && i < dto.belgePuanlari.Count)
                        {
                            belgePuani = ParseDecimalSafe(dto.belgePuanlari[i]);
                        }

                        var belgeTuruId = await _lookup.BelgeTuruIdGetirVeyaOlusturAsync(belgeTuruAdi);
                        var kaydedilenYol = await DosyaKaydet(dosya, "belgeler", yeniBasvuru.GUID.ToString(), IzinliBelgeUzantilari);

                        enSonBelgeKodu++;

                        _context.Genel_Aday_Belgeler.Add(new Genel_Aday_Belgeler
                        {
                            GUID = Guid.NewGuid(),
                            basvuruID = yeniBasvuru.ID,
                            status = true,
                            belgeTuruID = belgeTuruId,
                            belgeKodu = enSonBelgeKodu,
                            belgeTarihi = simdi,
                            dosyaAdi = kaydedilenYol,
                            aciklama = belgeTuruAdi,
                            Puan = belgePuani
                        });
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Başvurunuz, belgeleriniz ve tercihleriniz başarıyla kaydedildi!",
                    data = yeniBasvuru
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Başvuru kaydedilirken hata oluştu.", error = ex.Message });
            }
        }

        // ================================================================
        // BAŞVURU LİSTESİ
        // ================================================================
        [HttpGet("liste")]
        public async Task<IActionResult> BasvuruListesi()
        {
            try
            {
                var oturumAdayId = GetOturumAcanAdayId();
                if (oturumAdayId == null)
                    return Unauthorized(new { message = "Oturum bilgisi geçersiz." });

                var list = await _context.Genel_Aday_Basvurulari
                    .Where(x => x.adayOgrenciID == oturumAdayId.Value || x.ogrenciID == oturumAdayId.Value)
                    .OrderByDescending(x => x.ID)
                    .ToListAsync();

                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Başvurular listelenirken hata oluştu.", error = ex.Message });
            }
        }

        // ================================================================
        // Yardımcı metodlar
        // ================================================================

        private static List<(string fakulte, string bolum)> BuildTercihSatirlari(BasvuruSubmitDto dto)
        {
            var sonuc = new List<(string, string)>();
            if (dto.tercihBolumler == null) return sonuc;

            for (int i = 0; i < dto.tercihBolumler.Count; i++)
            {
                var bolum = dto.tercihBolumler[i];
                if (string.IsNullOrWhiteSpace(bolum)) continue;

                var fakulte = (dto.tercihFakulteler != null && i < dto.tercihFakulteler.Count)
                    ? dto.tercihFakulteler[i]
                    : string.Empty;

                sonuc.Add((fakulte, bolum));
            }
            return sonuc;
        }

        private static string BuildAciklama(BasvuruSubmitDto dto, List<(string fakulte, string bolum)> tercihler)
        {
            var sb = new StringBuilder();
            if (tercihler.Count > 0)
            {
                var ilkTercih = tercihler[0];
                sb.Append(string.IsNullOrWhiteSpace(ilkTercih.fakulte) ? "-" : ilkTercih.fakulte)
                  .Append(" / ")
                  .Append(ilkTercih.bolum);

                if (tercihler.Count > 1)
                    sb.Append($" (+{tercihler.Count - 1} tercih daha)");
            }
            if (!string.IsNullOrWhiteSpace(dto.sinavTuru))
                sb.Append($" | Sınav: {dto.sinavTuru}");
            if (!string.IsNullOrWhiteSpace(dto.sinavPuani))
                sb.Append($" ({dto.sinavPuani} puan)");
            return sb.ToString();
        }

        private static decimal? ParseDecimalSafe(string? deger)
        {
            if (string.IsNullOrWhiteSpace(deger)) return null;
            var temiz = deger.Trim();

            if (decimal.TryParse(temiz, NumberStyles.Any, CultureInfo.InvariantCulture, out var sonucNokta))
                return sonucNokta;

            var virgullu = temiz.Replace(',', '.');
            if (decimal.TryParse(virgullu, NumberStyles.Any, CultureInfo.InvariantCulture, out var sonucVirgul))
                return sonucVirgul;

            return null;
        }

        private async Task<string> DosyaKaydet(IFormFile dosya, string klasor, string altKlasor, string[] izinliUzantilar)
        {
            if (dosya.Length > MaxDosyaBoyutuBayt)
                throw new InvalidOperationException($"'{dosya.FileName}' dosyası çok büyük. Maksimum dosya boyutu 10 MB'dır.");

            var uzanti = Path.GetExtension(dosya.FileName)?.ToLowerInvariant() ?? string.Empty;
            if (string.IsNullOrEmpty(uzanti) || !izinliUzantilar.Contains(uzanti))
            {
                var izinliListesi = string.Join(", ", izinliUzantilar);
                throw new InvalidOperationException(
                    $"'{dosya.FileName}' geçersiz bir dosya türü. İzin verilen türler: {izinliListesi}");
            }

            var beklenenContentTypeOnEkleri = new[] { "image/", "application/pdf" };
            var contentTypeGecerliMi = beklenenContentTypeOnEkleri.Any(on => dosya.ContentType.StartsWith(on, StringComparison.OrdinalIgnoreCase));
            if (!contentTypeGecerliMi)
            {
                throw new InvalidOperationException($"'{dosya.FileName}' dosyasının içerik türü desteklenmiyor.");
            }

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var hedefKlasor = Path.Combine(webRoot, "uploads", klasor, altKlasor);
            Directory.CreateDirectory(hedefKlasor);

            var guvenliAd = $"{Guid.NewGuid()}{uzanti}";
            var tamYol = Path.Combine(hedefKlasor, guvenliAd);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            return $"/uploads/{klasor}/{altKlasor}/{guvenliAd}";
        }
    }
}