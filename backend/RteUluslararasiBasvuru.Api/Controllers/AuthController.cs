using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RteUluslararasiBasvuru.Api.Data;
using RteUluslararasiBasvuru.Api.Models;
using RteUluslararasiBasvuru.Api.Services;

namespace RteUluslararasiBasvuru.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // ================================================================
        // Kayıt Ol (Register)
        // ================================================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Genel_AdayOgrenci yeniAday)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(yeniAday.ePosta) || string.IsNullOrWhiteSpace(yeniAday.sifre))
                    return BadRequest(new { message = "E-posta ve şifre zorunludur." });

                var epostaTemiz = yeniAday.ePosta.Trim().ToLowerInvariant();

                // Aynı e-posta ile ikinci kez kayıt açılmasını engelle
                var mevcutVarMi = await _context.Genel_AdayOgrenci
                    .AnyAsync(x => x.ePosta.ToLower() == epostaTemiz);
                if (mevcutVarMi)
                    return BadRequest(new { message = "Bu e-posta adresiyle zaten bir kayıt mevcut." });

                if (yeniAday.guid == Guid.Empty)
                {
                    yeniAday.guid = Guid.NewGuid();
                }

                yeniAday.ePosta = epostaTemiz;

                // DÜZELTME: Şifre artık düz metin değil, BCrypt ile hash'lenerek saklanıyor.
                yeniAday.sifre = BCrypt.Net.BCrypt.HashPassword(yeniAday.sifre);

                _context.Genel_AdayOgrenci.Add(yeniAday);
                await _context.SaveChangesAsync();

                // DÜZELTME: Client'a artık şifre (hash'lenmiş bile olsa) DÖNMÜYOR.
                // Sadece gerekli, güvenli alanlar dönüyor.
                return Ok(new
                {
                    message = "Kayıt başarıyla oluşturuldu!",
                    data = new
                    {
                        yeniAday.ID,
                        yeniAday.ad,
                        yeniAday.soyad,
                        yeniAday.ePosta
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Kayıt sırasında bir hata oluştu.", error = ex.Message });
            }
        }

        // ================================================================
        // Giriş Yap (Login) — artık JWT token da dönüyor
        // ================================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(loginDto.EPosta) || string.IsNullOrWhiteSpace(loginDto.Sifre))
                    return BadRequest(new { message = "E-posta ve şifre zorunludur." });

                var epostaTemiz = loginDto.EPosta.Trim().ToLowerInvariant();

                var ogrenci = await _context.Genel_AdayOgrenci
                    .FirstOrDefaultAsync(x => x.ePosta.ToLower() == epostaTemiz);

                if (ogrenci == null)
                    return Unauthorized(new { message = "E-posta veya şifre hatalı!" });

                bool sifreDogruMu;

                // BCrypt hash'leri her zaman "$2" ile başlar. Eğer veritabanında hâlâ
                // eski (düz metin) bir şifre varsa, bir kereliğine düz metin karşılaştırması
                // yapılır; doğruysa arka planda otomatik olarak hash'e çevrilip kaydedilir.
                // Böylece mevcut test kullanıcılarının şifresini elle sıfırlaman gerekmez.
                if (ogrenci.sifre != null && ogrenci.sifre.StartsWith("$2"))
                {
                    sifreDogruMu = BCrypt.Net.BCrypt.Verify(loginDto.Sifre, ogrenci.sifre);
                }
                else
                {
                    sifreDogruMu = ogrenci.sifre == loginDto.Sifre;
                    if (sifreDogruMu)
                    {
                        ogrenci.sifre = BCrypt.Net.BCrypt.HashPassword(loginDto.Sifre);
                        await _context.SaveChangesAsync();
                    }
                }

                if (!sifreDogruMu)
                    return Unauthorized(new { message = "E-posta veya şifre hatalı!" });

                // DÜZELTME: Artık giriş başarılı olunca imzalı bir JWT token üretiliyor.
                // Frontend bundan sonraki her istekte bu token'ı göndermeli.
                var token = _tokenService.TokenUret(ogrenci);

                return Ok(new
                {
                    message = "Giriş başarılı!",
                    token,
                    data = new
                    {
                        ogrenci.ID,
                        ogrenci.ad,
                        ogrenci.soyad,
                        ogrenci.ePosta
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Giriş sırasında bir hata oluştu.", error = ex.Message });
            }
        }

        // ================================================================
        // Oturum Doğrulama (sayfa yenilendiğinde token hâlâ geçerli mi diye
        // kontrol etmek için frontend bunu çağırır)
        // ================================================================
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idStr, out var id))
                return Unauthorized(new { message = "Token içinde geçerli bir kullanıcı kimliği yok." });

            var ogrenci = await _context.Genel_AdayOgrenci.FindAsync(id);
            if (ogrenci == null)
                return Unauthorized(new { message = "Kullanıcı bulunamadı." });

            return Ok(new
            {
                data = new
                {
                    ogrenci.ID,
                    ogrenci.ad,
                    ogrenci.soyad,
                    ogrenci.ePosta
                }
            });
        }
    }

    public class LoginDto
    {
        public string EPosta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }
}