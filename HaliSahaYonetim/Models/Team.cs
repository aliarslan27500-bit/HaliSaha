using System;
using System.Drawing;

namespace HaliSahaYonetim.Models
{
    /// <summary>Takım bilgisi. (Tablo: Takimlar)</summary>
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CaptainName { get; set; }
        public string CaptainPhone { get; set; }
        public int PlayerCount { get; set; }
        public int TotalMatches { get; set; }
        public int Wins { get; set; }
        public Color JerseyColor { get; set; }       // Kart üzerindeki renk
        public DateTime? LastReservation { get; set; }

        /// <summary>Galibiyet yüzdesi (0-100).</summary>
        public int WinRate
        {
            get { return TotalMatches == 0 ? 0 : Wins * 100 / TotalMatches; }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
