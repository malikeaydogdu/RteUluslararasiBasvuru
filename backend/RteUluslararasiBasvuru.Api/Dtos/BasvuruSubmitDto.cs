using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace RteUluslararasiBasvuru.Api.Dtos
{
    /// <summary>
    /// Frontend'den multipart/form-data ile gelen TÜM başvuru verisini taşır.
    /// </summary>
    public class BasvuruSubmitDto
    {
        // --- Kimlik Bilgileri ---
        public string? tcKimlikNu { get; set; }
        public string? pasaportNo { get; set; }
        public string? ad { get; set; }
        public string? soyad { get; set; }
        public string? ePosta { get; set; }
        public string? uyrukAdi { get; set; }
        public string? ikinciUyrukAdi { get; set; }
        public string? cinsiyetAdi { get; set; }
        public string? anaAdi { get; set; }
        public string? babaAdi { get; set; }
        public string? dogumYeri { get; set; }
        public DateTime? dogumTarihi { get; set; }
        public bool? hasMaviKart { get; set; }
        public bool? hasAcenta { get; set; }
        public string? acentaAdi { get; set; }

        // --- YENİ: KVKK Onayı ---
        // Kullanıcı KVKK Aydınlatma Metni'ni okuyup onaylamadan başvuru KABUL EDİLMEZ.
        public bool kvkkOnay { get; set; }

        // --- YENİ: Askerlik Bilgileri (erkek T.C. vatandaşı adaylar için) ---
        // askerlikDurumu metin olarak gelir: "Yapıldı" | "Muaf" | "Tecilli" | "Yapılmadı"
        public string? askerlikDurumu { get; set; }
        public DateTime? tecilTarihi { get; set; } // sadece "Tecilli" seçilirse anlamlı
        public string? askerlikDairesi { get; set; }

        // --- Lise Bilgileri ---
        public string? liseAdi { get; set; }
        public string? liseAlan { get; set; }
        public string? liseUlke { get; set; }
        public string? liseSehir { get; set; }
        public int? liseNotSistemi { get; set; }
        public decimal? liseNot { get; set; }
        public string? liseMezuniyetTarih { get; set; }

        // --- İletişim Bilgileri ---
        public string? iletisimUlke { get; set; }
        public string? iletisimIl { get; set; }
        public string? iletisimIlce { get; set; }
        public string? iletisimAdres { get; set; }
        public string? iletisimEPosta { get; set; }
        public string? iletisimSabitTel { get; set; }
        public string? iletisimCepTel { get; set; }

        // --- Tercih Bilgileri (en fazla 4, sıralı) ---
        public List<string>? tercihFakulteler { get; set; }
        public List<string>? tercihBolumler { get; set; }

        // --- Sınav Bilgileri ---
        public string? sinavTuru { get; set; }
        public string? sinavAdi { get; set; }
        public DateTime? sinavTarihi { get; set; }
        public string? sinavNotSistemi { get; set; }
        public string? sinavPuani { get; set; }

        // --- Dosyalar ---
        public IFormFile? fotograf { get; set; }
        public List<IFormFile>? belgeler { get; set; }
        public List<string>? belgeTurleri { get; set; }
        public List<string>? belgePuanlari { get; set; }
    }
}