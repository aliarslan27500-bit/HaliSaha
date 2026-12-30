using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Helpers
{
    /// <summary>
    /// ORTAK ARAYÜZ YARDIMCILARI
    /// - Para biçimi (₺8.450)
    /// - Yuvarlatılmış köşeler (Tag = "card" olan paneller)
    /// - Modern DataGridView görünümü + satır hover efekti
    /// - Durum rozetleri (Onaylandı / Bekliyor / İptal ...)
    /// - TextBox içinde silik ipucu yazısı (placeholder)
    /// Designer dosyalarına dokunmadan, sayfa açılırken (Load) uygulanır.
    /// </summary>
    public static class UiHelper
    {
        #region Biçimlendirme

        public static string Money(decimal value)
        {
            return "₺" + value.ToString("N0");
        }

        #endregion

        #region Ekran ölçeği (DPI)

        private static float dpiFactor;

        /// <summary>
        /// Ekran ölçek katsayısı: %100 → 1.0, %125 → 1.25, %150 → 1.5.
        /// Designer formları kendini otomatik ölçekler; kod ile oluşturulan kartlar bunu kullanır.
        /// </summary>
        public static float DpiFactor
        {
            get
            {
                if (dpiFactor <= 0)
                    using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) dpiFactor = g.DpiX / 96f;
                return dpiFactor;
            }
        }

        /// <summary>Kod ile oluşturulan bir kontrolü (ve içindekileri) ekran ölçeğine göre büyütür.</summary>
        public static void ScaleForDpi(Control control)
        {
            if (Math.Abs(DpiFactor - 1f) > 0.01f)
                control.Scale(new SizeF(DpiFactor, DpiFactor));
        }

        /// <summary>Piksel değerini ekran ölçeğine göre çevirir (çizim kodları için).</summary>
        public static int Dpi(int value)
        {
            return (int)Math.Round(value * DpiFactor);
        }

        #endregion

        #region Yuvarlatılmış köşeler

        /// <summary>
        /// Formdaki Tag özelliği "card" olan tüm panelleri ve düz (flat) butonları yuvarlatır.
        /// Designer'da bir panelin Tag'ine "card" yazmanız yeterlidir.
        /// </summary>
        public static void ApplyRoundedCorners(Control root)
        {
            foreach (Control c in root.Controls)
            {
                string tag = c.Tag as string;
                if (tag == "card") MakeRounded(c, 14);
                else if (tag == "badge") MakeRounded(c, c.Height / 2);
                else if (c is Button && ((Button)c).FlatStyle == FlatStyle.Flat && c.Dock == DockStyle.None) MakeRounded(c, 8);

                if (c.HasChildren) ApplyRoundedCorners(c);
            }
        }

        /// <summary>Kontrolün köşelerini yuvarlatır. Boyut değişince yeniden hesaplanır.</summary>
        public static void MakeRounded(Control control, int radius)
        {
            ApplyRegion(control, radius);
            control.Resize += (s, e) => ApplyRegion(control, radius);
        }

        private static void ApplyRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                control.Region = new Region(path);
            }
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion

        #region Durum renkleri ve rozetler

        /// <summary>Durum metnine göre yazı ve arka plan rengini verir.</summary>
        public static void GetStatusColors(string status, out Color fore, out Color back)
        {
            switch (status)
            {
                case ReservationStatus.Onaylandi:
                case PaymentStatus.Odendi:
                case FieldStatus.Musait:
                case "Aktif":
                    fore = UiTheme.GreenDark; back = UiTheme.GreenLight; break;

                case ReservationStatus.Iptal:
                case PaymentStatus.Odenmedi:
                case FieldStatus.Dolu:
                case PaymentRecordStatus.Bekliyor:
                    fore = UiTheme.RedDark; back = UiTheme.RedLight; break;

                case ReservationStatus.Bekliyor:
                case PaymentStatus.Kismi:
                case FieldStatus.Bakimda:
                    fore = UiTheme.YellowDark; back = UiTheme.YellowLight; break;

                case ReservationStatus.Tamamlandi:
                    fore = UiTheme.BlueDark; back = UiTheme.BlueLight; break;

                default:
                    fore = UiTheme.Muted; back = UiTheme.GrayLight; break;
            }
        }

        /// <summary>Bir Label'ı durum rozeti gibi boyar (Müsait / Dolu / Bakımda ...).</summary>
        public static void StyleBadge(Label label, string status)
        {
            Color fore, back;
            GetStatusColors(status, out fore, out back);
            label.Text = status;
            label.ForeColor = fore;
            label.BackColor = back;
        }

        /// <summary>Durum için küçük renkli nokta simgesi.</summary>
        public static string StatusDot(string status)
        {
            if (status == FieldStatus.Musait) return "🟢";
            if (status == FieldStatus.Dolu) return "🔴";
            return "🟡";
        }

        #endregion

        #region DataGridView

        /// <summary>
        /// Tablolara modern görünüm verir: açık başlık, geniş satır, yatay çizgiler,
        /// satır üzerine gelince renk değişimi (hover).
        /// badgeColumns: rozet (renkli etiket) olarak çizilecek kolon adları.
        /// </summary>
        public static void StyleGrid(DataGridView grid, params string[] badgeColumns)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.GridColor = UiTheme.Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.TableHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.TableHeader;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            grid.DefaultCellStyle.ForeColor = UiTheme.DarkGray;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 252, 231);
            grid.DefaultCellStyle.SelectionForeColor = UiTheme.DarkGray;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // Sabit genişlikli kolonlar (ör. 👁 ✏ 🗑) %125 / %150 ekranlarda da sığsın
            // (DataGridView kolon genişliklerini kendisi ölçeklemez)
            if (Math.Abs(DpiFactor - 1f) > 0.01f)
            {
                foreach (DataGridViewColumn c in grid.Columns)
                {
                    if (c.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.Fill) continue;
                    c.MinimumWidth = Dpi(c.MinimumWidth);
                    c.Width = Dpi(c.Width);
                }
            }

            // Hover efekti
            grid.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0) grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = UiTheme.RowHover;
            };
            grid.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count) grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
            };

            // Rozet kolonları
            if (badgeColumns.Length > 0)
            {
                grid.CellPainting += (s, e) =>
                {
                    if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                    if (Array.IndexOf(badgeColumns, grid.Columns[e.ColumnIndex].Name) < 0) return;
                    PaintBadgeCell(e);
                };
            }
        }

        private static void PaintBadgeCell(DataGridViewCellPaintingEventArgs e)
        {
            e.PaintBackground(e.CellBounds, true);
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrEmpty(text))
            {
                e.Handled = true;
                return;
            }

            Color fore, back;
            GetStatusColors(text, out fore, out back);

            using (Font font = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                Size textSize = TextRenderer.MeasureText(text, font);
                int pillH = Dpi(24);
                Rectangle pill = new Rectangle(e.CellBounds.X + Dpi(8), e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2,
                                               Math.Min(textSize.Width + Dpi(14), e.CellBounds.Width - Dpi(12)), pillH);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundedRect(pill, pillH / 2))
                using (SolidBrush brush = new SolidBrush(back))
                {
                    e.Graphics.FillPath(brush, path);
                }
                TextRenderer.DrawText(e.Graphics, text, font, pill, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            e.Handled = true;
        }

        public static void AlignRight(params DataGridViewColumn[] columns)
        {
            foreach (DataGridViewColumn c in columns)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
            }
        }

        /// <summary>İşlem (👁 ✏ 🗑) kolonları: ortalı, emoji yazı tipi, el imleci.</summary>
        public static void StyleActionColumns(DataGridView grid, params DataGridViewColumn[] columns)
        {
            foreach (DataGridViewColumn c in columns)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Font = new Font("Segoe UI Emoji", 10F);
                c.DefaultCellStyle.Padding = new Padding(0);
            }

            grid.CellMouseMove += (s, e) =>
            {
                bool isAction = e.ColumnIndex >= 0 && e.RowIndex >= 0 && Array.IndexOf(columns, grid.Columns[e.ColumnIndex]) >= 0;
                grid.Cursor = isAction ? Cursors.Hand : Cursors.Default;
            };
        }

        #endregion

        #region Placeholder (silik ipucu yazısı)

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        /// <summary>TextBox boşken silik ipucu yazısı gösterir. (Windows'un kendi özelliği)</summary>
        public static void SetPlaceholder(TextBox textBox, string text)
        {
            try
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, text);
            }
            catch
            {
                // Windows dışı ortamlarda desteklenmez, sorun değil.
            }
        }

        #endregion

        #region Mesaj kutuları

        /// <summary>CSV dosyasını kaydeder. Dosya Excel'de açıksa program çökmez, uyarı verir.</summary>
        public static void SaveCsv(string path, string content)
        {
            try
            {
                System.IO.File.WriteAllText(path, content, new System.Text.UTF8Encoding(true));
                ShowInfo("Dosya kaydedildi:\n" + path);
            }
            catch (Exception ex)
            {
                ShowWarning("Dosya kaydedilemedi. Dosya Excel'de açıksa kapatıp tekrar deneyin.\n\n" + ex.Message);
            }
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion
    }
}
