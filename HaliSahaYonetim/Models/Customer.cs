using System;

namespace HaliSahaYonetim.Models
{
    /// <summary>Müşteri bilgisi. (Tablo: Musteriler)</summary>
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string TeamName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public Customer()
        {
            IsActive = true;
            CreatedDate = DateTime.Today;
        }

        public override string ToString()
        {
            return FullName;
        }
    }
}
