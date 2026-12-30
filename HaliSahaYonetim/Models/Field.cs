namespace HaliSahaYonetim.Models
{
    /// <summary>Halı saha bilgisi. (Tablo: Sahalar)</summary>
    public class Field
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FieldType { get; set; }        // 7+1 Kişilik, 6+1 Kişilik ...
        public decimal HourlyPrice { get; set; }      // Gündüz saatlik ücret
        public decimal NightPrice { get; set; }       // Akşam (18:00 sonrası) saatlik ücret
        public bool IsIndoor { get; set; }           // Kapalı saha mı?
        public bool HasLighting { get; set; }
        public bool IsUnderMaintenance { get; set; }
        public string Description { get; set; }

        /// <summary>Akşam ücretinin başladığı saat.</summary>
        public const int NightStartHour = 18;

        /// <summary>Başlangıç saatine göre saatlik ücret (gündüz / akşam).</summary>
        public decimal PriceAt(int hour)
        {
            return hour >= NightStartHour ? NightPrice : HourlyPrice;
        }

        // Aynı saha tablodan iki kez okunsa da eşit sayılsın (ComboBox seçimi için)
        public override bool Equals(object obj)
        {
            Field other = obj as Field;
            return other != null && other.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
