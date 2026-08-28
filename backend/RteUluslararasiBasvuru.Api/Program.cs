using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RteUluslararasiBasvuru.Api.Data;
using RteUluslararasiBasvuru.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS Politikasýný Güncelliyoruz (Frontend portlarý 5173 ve 5175'e tam yetki veriyoruz)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5175", "https://localhost:5173", "https://localhost:5175")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// SQL Server Veritabaný Baðlantýsýný Kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// LookupService (ülke/program/belge türü/cinsiyet get-or-create servisi)
builder.Services.AddScoped<LookupService>();

// YENÝ: JWT token üretme servisi
builder.Services.AddScoped<TokenService>();

// YENÝ: JWT Bearer Authentication kurulumu.
// Bu, gelen isteklerdeki "Authorization: Bearer <token>" baþlýðýný okuyup
// token'ýn imzasýný appsettings.json'daki Jwt:Key ile doðrulayan mekanizmadýr.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("appsettings.json içinde Jwt:Key tanýmlý deðil.");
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
            ClockSkew = TimeSpan.FromMinutes(2) // sunucu saatleri arasýnda küçük tolerans
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Geliþtirme ortamýnda Swagger'ý aktif edelim
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. CORS'u Middleware Sýralamasýna Ekliyoruz (En üst sýralarda yer almalý)
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

// 3. Statik Dosya Sunumu (wwwroot/uploads altýndaki fotoðraf/belge dosyalarýna
//    tarayýcýdan eriþim için ZORUNLU). UseAuthorization'dan önce olmalý.
app.UseStaticFiles();

// YENÝ: Sýralama ÖNEMLÝ — önce kimliði doðrula (Authentication), sonra yetkiyi kontrol et (Authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();