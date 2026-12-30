using System;

namespace HaliSahaYonetim.Models
{
    /// <summary>Rezervasyon bilgisi. (Tablo: Rezervasyonlar)</summary>
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int StartHour { get; set; }           // 19  -> 19:00
        public int EndHour { get; set; }             // 20  -> 20:00 (24 = gece yarısı)
        public int FieldId { get; set; }
        public string FieldName { get; set; }
        public string CustomerName { get; set; }
        public string TeamName { get; set; }
        public string Phone { get; set; }
        public decimal HourlyPrice { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }

        public int DurationHours
        {
            get { return EndHour - StartHour; }
        }

        public decimal TotalPrice
        {
            get { return HourlyPrice * DurationHours; }
        }

        /// <summary>"19:00 - 20:00" biçiminde saat aralığı.</summary>
        public string TimeText
        {
            get { return HourText(StartHour) + " - " + HourText(EndHour); }
        }

        public bool IsCancelled
        {
            get { return Status == ReservationStatus.Iptal; }
        }

        /// <summary>Bu rezervasyon verilen saati kapsıyor mu?</summary>
        public bool Covers(int hour)
        {
            return hour >= StartHour && hour < EndHour;
        }

        public static string HourText(int hour)
        {
            return (hour % 24).ToString("00") + ":00";
        }
    }
}
