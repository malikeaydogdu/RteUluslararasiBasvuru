using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    /// <summary>
    /// Fakülte + Bölüm (program) lookup tablosu.
    /// Kullanıcının wizard'da seçtiği fakülte/bölüm kombinasyonu ilk kez görülüyorsa
    /// otomatik olarak buraya gerçek isimleriyle eklenir ve gerçek bir ID üretilir.
    /// </summary>
    public class Genel_Programlar
    {
        public int ID { get; set; }
        public string fakulteAdi { get; set; } = string.Empty;
        public string bolumAdi { get; set; } = string.Empty;
    }
}
