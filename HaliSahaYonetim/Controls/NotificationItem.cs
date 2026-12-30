using System;
using System.Drawing;
using System.Windows.Forms;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Controls
{
    /// <summary>
    /// BİLDİRİM SATIRI (Dashboard bildirim paneli)
    /// Solda renkli simge, ortada mesaj, altında "5 dk önce" bilgisi.
    /// </summary>
    public class NotificationItem : Panel
    {
        public NotificationItem(Notification n, int width)
        {
            Size = new Size(width, 60);
            Margin = new Padding(0, 0, 0, 6);
            BackColor = Color.White;

            Color fore, back;
            string icon;
            switch (n.Type)
            {
                case NotificationType.Success: fore = UiTheme.GreenDark; back = UiTheme.GreenLight; icon = "🔔"; break;
                case NotificationType.Warning: fore = UiTheme.YellowDark; back = UiTheme.YellowLight; icon = "⚠"; break;
                case NotificationType.Error: fore = UiTheme.RedDark; back = UiTheme.RedLight; icon = "🔔"; break;
                default: fore = UiTheme.BlueDark; back = UiTheme.BlueLight; icon = "ℹ"; break;
            }

            Label lblIcon = new Label
            {
                Text = icon,
                Location = new Point(4, 10),
                Size = new Size(36, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Emoji", 11F),
                ForeColor = fore,
                BackColor = back
            };

            Label lblMessage = new Label
            {
                Text = n.Message,
                Location = new Point(50, 6),
                Size = new Size(width - 56, 34),
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.DarkGray,
                AutoEllipsis = true
            };

            Label lblTime = new Label
            {
                Text = TimeAgo(n.Time),
                Location = new Point(50, 40),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F),
                ForeColor = UiTheme.Muted
            };

            Controls.Add(lblIcon);
            Controls.Add(lblMessage);
            Controls.Add(lblTime);
            UiHelper.MakeRounded(lblIcon, 18);
        }

        public static string TimeAgo(DateTime time)
        {
            TimeSpan diff = DateTime.Now - time;
            if (diff.TotalMinutes < 1) return "Az önce";
            if (diff.TotalMinutes < 60) return (int)diff.TotalMinutes + " dk önce";
            if (diff.TotalHours < 24) return (int)diff.TotalHours + " saat önce";
            return time.ToString("dd.MM.yyyy HH:mm");
        }
    }
}
