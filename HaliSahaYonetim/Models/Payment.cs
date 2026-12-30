using System;

namespace HaliSahaYonetim.Models
{
    /// <summary>Ödeme kaydı. (Tablo: Odemeler)</summary>
    public class Payment
    {
        public int Id { get; set; }
        public string TransactionNo { get; set; }
        public DateTime Date { get; set; }
        public int ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string ReservationText { get; set; }   // "Saha 1 • 29.09 19:00"
        public decimal Amount { get; set; }
        public string Method { get; set; }
        public string Status { get; set; }
    }
}
