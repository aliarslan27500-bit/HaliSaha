using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Controls
{
    /// <summary>
    /// SAHA KARTI (Sahalar sayfası)
    /// Üstte kod ile çizilmiş halı saha görseli, altta saha bilgileri ve buton.
    /// Bu kart kod ile oluşturulur (Designer'da sürüklenmez), bu yüzden tasarım ekranını etkilemez.
    /// </summary>
    public class FieldCard : Panel
    {
        public Field Field { get; private set; }
        public string Status { get; private set; }

        /// <summary>"Rezervasyon Yap" veya "Detay" butonuna basılınca tetiklenir.</summary>
        public event EventHandler ActionClicked;

        public FieldCard(Field field)
        {
            Field = field;
            Status = DataService.GetFieldStatusNow(field);

            Size = new Size(300, 340);
            BackColor = Color.White;
            Margin = new Padding(0, 0, 20, 20);
            DoubleBuffered = true;

            // --- Saha görseli ---
            Panel pnlPitch = new Panel { Location = new Point(0, 0), Size = new Size(300, 150) };
            pnlPitch.Paint += (s, e) => DrawPitch(e.Graphics, pnlPitch.ClientRectangle, field.IsUnderMaintenance);

            Label lblBadge = new Label
            {
                AutoSize = false,
                Size = new Size(96, 26),
                Location = new Point(12, 12),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            UiHelper.StyleBadge(lblBadge, Status);
            lblBadge.Text = "● " + Status;
            pnlPitch.Controls.Add(lblBadge);

            Label lblIndoor = new Label
            {
                AutoSize = false,
                Size = new Size(70, 26),
                Location = new Point(218, 12),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(200, 15, 23, 42),
                ForeColor = Color.White,
                Text = field.IsIndoor ? "KAPALI" : "AÇIK"
            };
            pnlPitch.Controls.Add(lblIndoor);

            // --- Bilgiler ---
            Label lblName = new Label
            {
                Text = field.Name,
                Location = new Point(16, 160),
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = UiTheme.DarkGray
            };

            Label lblType = new Label
            {
                Text = field.FieldType + "  •  " + (field.HasLighting ? "Işıklı" : "Işıksız") + "  •  " + (field.IsIndoor ? "Kapalı" : "Açık"),
                Location = new Point(18, 192),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.Muted
            };

            Label lblPrice = new Label
            {
                Text = UiHelper.Money(field.HourlyPrice) + " / Saat",
                Location = new Point(16, 218),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = UiTheme.Green
            };

            Label lblToday = new Label
            {
                Text = "Bugün " + DataService.GetTodayReservationCount(field.Id) + " rezervasyon",
                Location = new Point(18, 250),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.Muted
            };

            bool canReserve = Status == FieldStatus.Musait;
            Button btnAction = new Button
            {
                Text = canReserve ? "Rezervasyon Yap" : "Detay",
                Location = new Point(16, 282),
                Size = new Size(268, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = canReserve ? UiTheme.Green : UiTheme.Navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.FlatAppearance.MouseOverBackColor = canReserve ? UiTheme.GreenDark : UiTheme.NavyLight;
            btnAction.Click += (s, e) => { if (ActionClicked != null) ActionClicked(this, EventArgs.Empty); };

            Controls.Add(pnlPitch);
            Controls.Add(lblName);
            Controls.Add(lblType);
            Controls.Add(lblPrice);
            Controls.Add(lblToday);
            Controls.Add(btnAction);

            UiHelper.ScaleForDpi(this);   // %125 / %150 ekranlarda kart da yazılarla birlikte büyüsün
            UiHelper.MakeRounded(this, 14);
            UiHelper.MakeRounded(lblBadge, 13);
            UiHelper.MakeRounded(lblIndoor, 13);
            UiHelper.MakeRounded(btnAction, 8);
        }

        /// <summary>Basit halı saha çizimi: çizgili çim, orta saha, kaleler.</summary>
        public static void DrawPitch(Graphics g, Rectangle r, bool maintenance)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color dark = maintenance ? Color.FromArgb(120, 113, 108) : Color.FromArgb(21, 128, 61);
            Color light = maintenance ? Color.FromArgb(140, 133, 128) : Color.FromArgb(22, 163, 74);

            int stripes = 8;
            float w = r.Width / (float)stripes;
            for (int i = 0; i < stripes; i++)
            {
                using (SolidBrush b = new SolidBrush(i % 2 == 0 ? dark : light))
                    g.FillRectangle(b, r.X + i * w, r.Y, w + 1, r.Height);
            }

            int m = UiHelper.Dpi(16), cr = UiHelper.Dpi(22), gw = UiHelper.Dpi(28), gh = UiHelper.Dpi(26);
            using (Pen pen = new Pen(Color.FromArgb(220, 255, 255, 255), UiHelper.Dpi(2)))
            {
                Rectangle field = new Rectangle(r.X + m, r.Y + m, r.Width - 2 * m, r.Height - 2 * m);
                g.DrawRectangle(pen, field);
                int cx = field.X + field.Width / 2, cy = field.Y + field.Height / 2;
                g.DrawLine(pen, cx, field.Y, cx, field.Bottom);
                g.DrawEllipse(pen, cx - cr, cy - cr, 2 * cr, 2 * cr);
                g.FillEllipse(Brushes.White, cx - 3, cy - 3, 6, 6);
                g.DrawRectangle(pen, field.X, cy - gh, gw, 2 * gh);
                g.DrawRectangle(pen, field.Right - gw, cy - gh, gw, 2 * gh);
            }

            if (maintenance)
            {
                using (Font f = new Font("Segoe UI", 11F, FontStyle.Bold))
                    TextRenderer.DrawText(g, "BAKIMDA", f, new Rectangle(r.X, r.Bottom - UiHelper.Dpi(40), r.Width, UiHelper.Dpi(30)), Color.White,
                        TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
