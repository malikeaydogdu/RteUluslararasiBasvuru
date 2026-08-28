using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    public class Genel_Aday_Belgeler
    {
        public int ID { get; set; }
        public Guid GUID { get; set; }
        public int? basvuruID { get; set; }
        public bool? status { get; set; }
        public int? belgeTuruID { get; set; }
        public DateTime? belgeTarihi { get; set; }
        public decimal? Puan { get; set; }
        public string? dosyaAdi { get; set; }
        public string? dosyaAdiTercume { get; set; }
        public string? aciklama { get; set; }
        public int? basvuruIDGs { get; set; }
        public int? basvuruIDYg { get; set; }
        public int? basvuruIDLu { get; set; }
        public int? basvuruIDMezunLu { get; set; }
        public int? liseNotSistemi { get; set; }
        public int? basvuruIDMezunluID { get; set; }
        public int? capYapBasvuruID { get; set; }
        public int? basvuruIDYgGanoOnline { get; set; }
        public int? basvuruIDYgMerkeziOnline { get; set; }
        public int? belgeKodu { get; set; }
        public int? basvuruIDYosOnline { get; set; }
        public int? basvuruIDYgYurtDisiOnline { get; set; }
        public int? basvuruIDOnlineKayit { get; set; }
        public int? basvuruIDSosyalTranskript { get; set; }
        public string? dersIcerikleriWebAdresi { get; set; }
    }
}

