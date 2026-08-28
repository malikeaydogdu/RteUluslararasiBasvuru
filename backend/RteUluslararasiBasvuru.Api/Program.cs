using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RteUluslararasiBasvuru.Api.Data;
using RteUluslararasiBasvuru.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS Politikasını Güncelliyoruz (Frontend portları 5173 ve 5175'e tam yetki veriyoruz)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5175", "https://localhost:5173", "https://localhost:5175")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// SQL Server Veritabanı Bağlantısını Kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// LookupService (ülke/program/belge türü/cinsiyet get-or-create servisi)
builder.Services.AddScoped<LookupService>();

// YENİ: JWT token üretme servisi
builder.Services.AddScoped<TokenService>();

// YENİ: JWT Bearer Authentication kurulumu.
// Bu, gelen isteklerdeki "Authorization: Bearer <token>" başlığını okuyup
// token'ın imzasını appsettings.json'daki Jwt:Key ile doğrulayan mekanizmadır.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("appsettings.json içinde Jwt:Key tanımlı değil.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "RteUluslararasiBasvuru.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "RteUluslararasiBasvuru.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2) // sunucu saatleri arasında küçük tolerans
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Geliştirme ortamında Swagger'ı aktif edelim
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. CORS'u Middleware Sıralamasına Ekliyoruz (En üst sıralarda yer almalı)
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

// 3. Statik Dosya Sunumu (wwwroot/uploads altındaki fotoğraf/belge dosyalarına
//    tarayıcıdan erişim için ZORUNLU). UseAuthorization'dan önce olmalı.
app.UseStaticFiles();

// YENİ: Sıralama ÖNEMLİ — önce kimliği doğrula (Authentication), sonra yetkiyi kontrol et (Authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
