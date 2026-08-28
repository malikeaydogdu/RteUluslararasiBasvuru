using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    public class Genel_AdayOgrenci
    {
        public int ID { get; set; }
        public Guid guid { get; set; }
        public string? tcKimlikNu { get; set; }
        public string? resimUrl { get; set; }
        public string ad { get; set; } = string.Empty;
        public string soyad { get; set; } = string.Empty;
        public string ePosta { get; set; } = string.Empty;
        public string sifre { get; set; } = string.Empty;
        public int? uyrukID { get; set; }
        public int? kanGrubuID { get; set; }
        public string? pasaportNo { get; set; }
        public string? anaAdi { get; set; }
        public string? babaAdi { get; set; }
        public string? NCSeri { get; set; }
        public int? cinsiyetID { get; set; }
        public string? dogumYeri { get; set; }
        public DateTime? dogumTarihi { get; set; }
        public int? NKOIL { get; set; }
        public int? NKOIlce { get; set; }
        public string? NKOMahKoy { get; set; }
        public string? NKOCiltNo { get; set; }
        public string? NKOAileSiraNo { get; set; }
        public string? NKOSiraNo { get; set; }
        public string? NKOVerildigiYer { get; set; }
        public DateTime? NKOVerilisTarihi { get; set; }
        public DateTime? kayitTarihi { get; set; }
        public bool? status { get; set; }
        public int? unipaID { get; set; }
        public bool? hasMaviKart { get; set; }
        public int? sinif { get; set; }
        public int? ikinciUyrukID { get; set; }
        public DateTime? kvkkOnayTarihi { get; set; }
        public bool? kvkkOnay { get; set; }
        public string? cepTel { get; set; }
        public bool? cepTelOnay { get; set; }
        public bool? hasAcenta { get; set; }
        public string? acentaAdi { get; set; }
        public bool? ozelOgrenci { get; set; }
        public string? belgeNo { get; set; }
    }
}

