using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    /// <summary>
    /// Belge türü lookup tablosu (ör. "Lise Diploması (Aslı)", "Pasaport / Passport").
    /// Wizard'daki 'documents' listesindeki isimler ilk kayıtta otomatik oluşturulur.
    /// </summary>
    public class Genel_BelgeTurleri
    {
        public int ID { get; set; }
        public string ad { get; set; } = string.Empty;
    }
}
