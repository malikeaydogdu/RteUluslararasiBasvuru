using System;
using System.Collections.Generic;

namespace RteUluslararasiBasvuru.Api.Models
{
    /// <summary>
    /// Ülke lookup tablosu. Sabit/varsayılan veri YOKTUR.
    /// Kullanıcı formda bir ülke seçtiğinde, bu tabloda o isim var mı diye bakılır;
    /// yoksa GERÇEK girilen isimle yeni bir satır oluşturulur (sallama ID üretilmez).
    /// </summary>
    public class Genel_Ulkeler
    {
        public int ID { get; set; }
        public string ad { get; set; } = string.Empty; // Ülke adı (ör. "Turkey", "Azerbaijan")
    }
}