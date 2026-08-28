using Microsoft.EntityFrameworkCore;
using RteUluslararasiBasvuru.Api.Models;
using System.Collections.Generic;

namespace RteUluslararasiBasvuru.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-N1QE9HT\\SQLEXPRESS;Database=RteUluslararasiBasvuruDb;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        // YENİ: e-posta artık veritabanı seviyesinde BENZERSİZ (UNIQUE).
        // Uygulama kodundaki kontrol (AuthController) tek başına yeterli değildi;
        // bu, aynı anda gelen iki isteğin bile ikinci kaydı geçirmesini
        // veritabanının kendisi engelleyerek kalıcı olarak çözer.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genel_AdayOgrenci>()
                .HasIndex(x => x.ePosta)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Genel_AdayOgrenci> Genel_AdayOgrenci { get; set; }
        public DbSet<Genel_Aday_Belgeler> Genel_Aday_Belgeler { get; set; }
        public DbSet<Genel_Aday_Tercihler> Genel_Aday_Tercihler { get; set; }
        public DbSet<Genel_Aday_Basvurulari> Genel_Aday_Basvurulari { get; set; }

        public DbSet<Genel_Ulkeler> Genel_Ulkeler { get; set; }
        public DbSet<Genel_Programlar> Genel_Programlar { get; set; }
        public DbSet<Genel_BelgeTurleri> Genel_BelgeTurleri { get; set; }
        public DbSet<Genel_Cinsiyetler> Genel_Cinsiyetler { get; set; }
    }
}