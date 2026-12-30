using System;

namespace HaliSahaYonetim.Models
{
    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error
    }

    /// <summary>Dashboard'daki bildirim paneli ve üst bardaki zil için bildirim.</summary>
    public class Notification
    {
        public NotificationType Type { get; set; }
        public string Message { get; set; }
        public DateTime Time { get; set; }
    }
}
