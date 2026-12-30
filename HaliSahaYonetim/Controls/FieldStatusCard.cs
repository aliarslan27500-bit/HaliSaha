using System.Drawing;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Controls
{
    /// <summary>
    /// DASHBOARD SAHA DURUM KARTI (küçük kart)
    /// Saha adı, durum rozeti, saha tipi, saatlik ücret ve bugünkü rezervasyon sayısı.
    /// </summary>
    public class FieldStatusCard : Panel
    {
        public FieldStatusCard(Field field)
        {
            string status = DataService.GetFieldStatusNow(field);
            Color fore, back;
            UiHelper.GetStatusColors(status, out fore, out back);

            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, 15, 0);
            BackColor = Color.White;

            Panel accent = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = fore };

            Label lblName = new Label
            {
                Text = field.Name.ToUpper(),
                Location = new Point(18, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = UiTheme.DarkGray
            };

            Label lblStatus = new Label
            {
                AutoSize = false,
                Size = new Size(84, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            UiHelper.StyleBadge(lblStatus, status);
            lblStatus.Text = "● " + status;

            Label lblType = new Label
            {
                Text = field.FieldType + "  •  " + UiHelper.Money(field.HourlyPrice) + "/saat",
                Location = new Point(19, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.Muted
            };

            Label lblToday = new Label
            {
                Text = "Bugün: " + DataService.GetTodayReservationCount(field.Id) + " rezervasyon",
                Location = new Point(19, 66),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UiTheme.DarkGray
            };

            Controls.Add(lblName);
            Controls.Add(lblStatus);
            Controls.Add(lblType);
            Controls.Add(lblToday);
            Controls.Add(accent);

            // Rozeti sağ üst köşeye yerleştir (kart boyutu değişince de sağda kalsın)
            Resize += (s, e) => lblStatus.Location = new Point(Width - lblStatus.Width - 12, 12);
            lblStatus.Location = new Point(Width - lblStatus.Width - 12, 12);

            UiHelper.MakeRounded(this, 12);
            UiHelper.MakeRounded(lblStatus, 12);
        }
    }
}
