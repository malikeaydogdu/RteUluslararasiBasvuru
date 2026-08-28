using System;

namespace RteUluslararasiBasvuru.Api.Models
{
    public class Genel_Aday_Tercihler
    {
        public int ID { get; set; }
        public Guid GUID { get; set; }
        public int? basvuruID { get; set; }
        public int? basvurulanProgramID { get; set; }
        public int? basvuruSonucu { get; set; }
        public bool? status { get; set; }
        public int? tercihSirasi { get; set; }
        public int? basariSonucSirasi { get; set; }
        public bool? aktif { get; set; }
        public bool? yerlesti { get; set; }
        public int? basvuruIDYosOy { get; set; }
    }
}
