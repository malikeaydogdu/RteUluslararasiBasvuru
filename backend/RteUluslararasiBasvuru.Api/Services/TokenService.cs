using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RteUluslararasiBasvuru.Api.Models;

namespace RteUluslararasiBasvuru.Api.Services
{
    /// <summary>
    /// Giriş yapan öğrenci için JWT (JSON Web Token) üretir.
    /// Bu token, öğrencinin GERÇEK kimliğini (ID, e-posta) taşır ve imzalıdır;
    /// istemci tarafından değiştirilemez/uydurulamaz. BasvuruController artık
    /// "kim olduğunu" bu token'dan okur, formdan/query'den gelen ID'ye güvenmez.
    /// </summary>
    public class TokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string TokenUret(Genel_AdayOgrenci aday)
        {
            var jwtKey = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("appsettings.json içinde Jwt:Key tanımlı değil.");
            var jwtIssuer = _config["Jwt:Issuer"] ?? "RteUluslararasiBasvuru.Api";
            var jwtAudience = _config["Jwt:Audience"] ?? "RteUluslararasiBasvuru.Client";
            var expireMinutes = _config.GetValue<int?>("Jwt:ExpireMinutes") ?? 120;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, aday.ID.ToString()),
                new Claim(ClaimTypes.Email, aday.ePosta),
                new Claim("ad", aday.ad ?? string.Empty),
                new Claim("soyad", aday.soyad ?? string.Empty)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}