using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Controls
{
    /// <summary>
    /// TAKIM KARTI (Takımlar sayfası)
    /// Forma renginde üst şerit, takım adı, kaptan, oyuncu / maç / galibiyet sayıları ve galibiyet oranı.
    /// </summary>
    public class TeamCard : Panel
    {
        public Team Team { get; private set; }
        public event EventHandler DetailClicked;

        public TeamCard(Team team)
        {
            Team = team;
            Size = new Size(290, 300);
            BackColor = Color.White;
            Margin = new Padding(0, 0, 20, 20);
            DoubleBuffered = true;

            // --- Üst şerit ---
            Panel pnlBanner = new Panel { Location = new Point(0, 0), Size = new Size(290, 76), BackColor = team.JerseyColor };
            pnlBanner.Paint += (s, e) => DrawLogo(e.Graphics, new Rectangle(UiHelper.Dpi(16), UiHelper.Dpi(14), UiHelper.Dpi(48), UiHelper.Dpi(48)), team);

            Label lblName = new Label
            {
                Text = team.Name,
                Location = new Point(74, 16),
                Size = new Size(206, 24),
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            Label lblCaptain = new Label
            {
                Text = "Kaptan: " + team.CaptainName,
                Location = new Point(75, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(235, 255, 255, 255),
                BackColor = Color.Transparent
            };
            pnlBanner.Controls.Add(lblName);
            pnlBanner.Controls.Add(lblCaptain);

            // --- İstatistikler ---
            Controls.Add(CreateStat("👥", team.PlayerCount.ToString(), "Oyuncu", 10));
            Controls.Add(CreateStat("⚽", team.TotalMatches.ToString(), "Maç", 100));
            Controls.Add(CreateStat("🏆", team.Wins.ToString(), "Galibiyet", 190));

            Label lblRate = new Label
            {
                Text = "Galibiyet oranı",
                Location = new Point(16, 170),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.Muted
            };
            Label lblRateValue = new Label
            {
                Text = "%" + team.WinRate,
                Location = new Point(230, 168),
                Size = new Size(44, 20),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = UiTheme.Green
            };

            Panel pnlRateBar = new Panel { Location = new Point(16, 194), Size = new Size(258, 8) };
            pnlRateBar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle track = new Rectangle(0, 0, pnlRateBar.Width - 1, pnlRateBar.Height - 1);
                using (GraphicsPath p = UiHelper.RoundedRect(track, 4))
                using (SolidBrush b = new SolidBrush(UiTheme.GrayLight)) e.Graphics.FillPath(b, p);
                int w = track.Width * team.WinRate / 100;
                if (w > 4)
                {
                    using (GraphicsPath p = UiHelper.RoundedRect(new Rectangle(0, 0, w, track.Height), 4))
                    using (SolidBrush b = new SolidBrush(UiTheme.Green)) e.Graphics.FillPath(b, p);
                }
            };

            Label lblLast = new Label
            {
                Text = "Son rezervasyon: " + (team.LastReservation.HasValue ? team.LastReservation.Value.ToString("dd.MM.yyyy") : "-"),
                Location = new Point(16, 214),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.Muted
            };

            Button btnDetail = new Button
            {
                Text = "Detay",
                Location = new Point(16, 244),
                Size = new Size(258, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = UiTheme.GrayLight,
                ForeColor = UiTheme.DarkGray,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDetail.FlatAppearance.BorderSize = 0;
            btnDetail.FlatAppearance.MouseOverBackColor = UiTheme.Border;
            btnDetail.Click += (s, e) => { if (DetailClicked != null) DetailClicked(this, EventArgs.Empty); };

            Controls.Add(pnlBanner);
            Controls.Add(lblRate);
            Controls.Add(lblRateValue);
            Controls.Add(pnlRateBar);
            Controls.Add(lblLast);
            Controls.Add(btnDetail);

            UiHelper.ScaleForDpi(this);   // %125 / %150 ekranlarda kart da yazılarla birlikte büyüsün
            UiHelper.MakeRounded(this, 14);
            UiHelper.MakeRounded(btnDetail, 8);
        }

        private Panel CreateStat(string icon, string value, string caption, int x)
        {
            Panel p = new Panel { Location = new Point(x, 88), Size = new Size(90, 70) };
            p.Controls.Add(new Label
            {
                Text = icon,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Emoji", 11F)
            });
            p.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(0, 22),
                Size = new Size(90, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = UiTheme.DarkGray
            });
            p.Controls.Add(new Label
            {
                Text = caption,
                Location = new Point(0, 48),
                Size = new Size(90, 18),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UiTheme.Muted
            });
            return p;
        }

        /// <summary>Takım adının baş harflerinden yuvarlak logo çizer.</summary>
        private static void DrawLogo(Graphics g, Rectangle r, Team team)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillEllipse(Brushes.White, r);
            string[] words = team.Name.Split(' ');
            string initials = words.Length > 1 ? words[0].Substring(0, 1) + words[1].Substring(0, 1) : team.Name.Substring(0, 2);
            using (Font f = new Font("Segoe UI", 13F, FontStyle.Bold))
                TextRenderer.DrawText(g, initials.ToUpper(), f, r, team.JerseyColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
