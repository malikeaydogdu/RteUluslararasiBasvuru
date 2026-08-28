using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    /// <summary>
    /// Cinsiyet lookup tablosu. Sadece 2 sabit değer olduğu için (Kadın/Erkek)
    /// bu tablo da diğerleri gibi get-or-create mantığıyla çalışır,
    /// böylece ekstra bir seed/migration adımına gerek kalmaz.
    /// </summary>
    public class Genel_Cinsiyetler
    {
        public int ID { get; set; }
        public string ad { get; set; } = string.Empty;
    }
}