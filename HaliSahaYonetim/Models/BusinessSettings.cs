namespace HaliSahaYonetim.Models
{
    /// <summary>İşletme ayarları. (Tablo: Ayarlar)</summary>
    public class BusinessSettings
    {
        public string BusinessName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int OpenHour { get; set; }
        public int CloseHour { get; set; }         // 24 = 00:00
        public bool OpenOnWeekends { get; set; }
        public bool OpenOnHolidays { get; set; }
        public int DefaultDuration { get; set; }   // Yeni rezervasyonda hazır gelen süre (saat)
        public bool NotifyNewReservation { get; set; }
        public bool NotifyPendingPayment { get; set; }
        public bool NotifyMaintenance { get; set; }
        public bool SmsReminder { get; set; }
        public int ReminderMinutes { get; set; }
    }
}
