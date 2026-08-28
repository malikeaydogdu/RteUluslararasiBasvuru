using System;


namespace RteUluslararasiBasvuru.Api.Models
{
    public class Genel_Aday_Basvurulari
    {
        public int ID { get; set; }
        public Guid GUID { get; set; }
        public int? adayOgrenciID { get; set; }
        public int? askerlikDurumTipi { get; set; }
        public DateTime? tecilTarihi { get; set; }
        public string? askerlikDairesi { get; set; }
        public int? basvurulanYilID { get; set; }
        public int? basvurulanDonemID { get; set; }
        public string? aktaranKullanici { get; set; }
        public DateTime? aktarimTarihi { get; set; }
        public int? basvuruSonucu { get; set; }
        public bool? basvuruKabulEdildi { get; set; }
        public DateTime? basvuruOnayTarihi { get; set; }
        public DateTime? kayitTarihi { get; set; }
        public bool? status { get; set; }
        public int? ogrenciID { get; set; }
        public int? aktaranKullaniciID { get; set; }
        public string? aciklama { get; set; }
        public DateTime? redZamani { get; set; }
        public int? basvuruTuru { get; set; }
        public string? iletisimAdres { get; set; }
        public string? iletisimIl { get; set; }
        public string? iletisimIlce { get; set; }
        public string? iletisimSabitTel { get; set; }
        public string? iletisimCepTel { get; set; }
        public string? iletisimEPosta { get; set; }
        public string? liseUlke { get; set; }
        public string? liseSehir { get; set; }
        public string? liseAdi { get; set; }
        public string? liseAlan { get; set; }
        public string? liseMezuniyetTarih { get; set; } // Not: Veri yapısında datetime veya string olabilir, koda göre ayarladık
        public string? turkceDuzeyi { get; set; }
        public bool? hasMaviKart { get; set; }
        public bool? ilanEdildi { get; set; }
        public int? liseNotSistemi { get; set; }
        public decimal? liseNot { get; set; }
        public string? iletisimUlke { get; set; }
        public decimal? yerlestirmePuani { get; set; }
        public int? yerlesmeSekli { get; set; }
        public int? yerlesilenProgramID { get; set; }
        public bool? yerlesmeSonucu { get; set; }
        public string? yerlestirmeAciklama { get; set; }
        public int? yerlestirmeSirasi { get; set; }
        public string? kabulMektubuID { get; set; }
        public bool? onlineKayitBelgeYukledi { get; set; }
        public DateTime? onlineKayitTarihi { get; set; }
        public bool? onlineBelgelerKabulEdildi { get; set; }
        public DateTime? onlineBelgeOnayTarihi { get; set; }
        public bool? yerlestirmePasif { get; set; }
    }
}
