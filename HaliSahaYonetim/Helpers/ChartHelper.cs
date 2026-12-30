using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HaliSahaYonetim.Helpers
{
    /// <summary>
    /// BASİT GRAFİK ÇİZİCİ
    /// Ek kütüphane kullanmadan, bir Panel'in Paint olayında GDI+ ile grafik çizer.
    /// Kullanım (Paint olayında):
    ///     ChartHelper.DrawBarChart(e.Graphics, pnlChart.ClientRectangle, etiketler, degerler, UiTheme.Green);
    /// </summary>
    public static class ChartHelper
    {
        private static readonly Font AxisFont = new Font("Segoe UI", 8F);
        private static readonly Font ValueFont = new Font("Segoe UI", 8F, FontStyle.Bold);

        /// <summary>Dikey sütun grafiği.</summary>
        public static void DrawBarChart(Graphics g, Rectangle bounds, string[] labels, double[] values, Color color, bool showValues)
        {
            Rectangle area = PrepareArea(g, bounds, values);
            if (area.Width <= 0 || area.Height <= 0 || values.Length == 0) return;

            double max = NiceMax(values);
            DrawGrid(g, area, max);

            float slot = area.Width / (float)values.Length;
            float barWidth = Math.Max(4, slot * 0.6f);
            int labelStep = Math.Max(1, (int)Math.Ceiling(values.Length / (area.Width / 45f)));

            using (SolidBrush brush = new SolidBrush(color))
            {
                for (int i = 0; i < values.Length; i++)
                {
                    float h = (float)(values[i] / max * area.Height);
                    float x = area.X + i * slot + (slot - barWidth) / 2;
                    RectangleF bar = new RectangleF(x, area.Bottom - h, barWidth, h);
                    if (h > 0)
                    {
                        using (GraphicsPath path = TopRoundedBar(bar, Math.Min(4, barWidth / 2)))
                            g.FillPath(brush, path);
                    }

                    if (showValues && values[i] > 0)
                        DrawCenteredText(g, values[i].ToString("N0"), ValueFont, UiTheme.DarkGray, x + barWidth / 2, bar.Y - 14);

                    if (i % labelStep == 0)
                        DrawCenteredText(g, labels[i], AxisFont, UiTheme.Muted, x + barWidth / 2, area.Bottom + 4);
                }
            }
        }

        /// <summary>Çizgi grafiği (alanı hafif dolgulu).</summary>
        public static void DrawLineChart(Graphics g, Rectangle bounds, string[] labels, double[] values, Color color)
        {
            Rectangle area = PrepareArea(g, bounds, values);
            if (area.Width <= 0 || area.Height <= 0 || values.Length == 0) return;

            double max = NiceMax(values);
            DrawGrid(g, area, max);

            PointF[] points = new PointF[values.Length];
            float step = values.Length > 1 ? area.Width / (float)(values.Length - 1) : 0;
            for (int i = 0; i < values.Length; i++)
                points[i] = new PointF(area.X + i * step, area.Bottom - (float)(values[i] / max * area.Height));

            if (points.Length > 1)
            {
                // Dolgu
                using (GraphicsPath fill = new GraphicsPath())
                {
                    fill.AddLines(points);
                    fill.AddLine(points[points.Length - 1], new PointF(points[points.Length - 1].X, area.Bottom));
                    fill.AddLine(new PointF(points[points.Length - 1].X, area.Bottom), new PointF(points[0].X, area.Bottom));
                    fill.CloseFigure();
                    using (LinearGradientBrush brush = new LinearGradientBrush(area, Color.FromArgb(70, color), Color.FromArgb(5, color), 90f))
                        g.FillPath(brush, fill);
                }

                using (Pen pen = new Pen(color, 2.5f) { LineJoin = LineJoin.Round })
                    g.DrawLines(pen, points);
            }

            int labelStep = Math.Max(1, (int)Math.Ceiling(values.Length / (area.Width / 45f)));
            using (SolidBrush dot = new SolidBrush(color))
            {
                for (int i = 0; i < points.Length; i++)
                {
                    if (values.Length <= 16) g.FillEllipse(dot, points[i].X - 3, points[i].Y - 3, 6, 6);
                    if (i % labelStep == 0)
                        DrawCenteredText(g, labels[i], AxisFont, UiTheme.Muted, points[i].X, area.Bottom + 4);
                }
            }
        }

        /// <summary>Yatay ilerleme çubukları (ör. saha kullanım oranı %).</summary>
        public static void DrawHorizontalBars(Graphics g, Rectangle bounds, string[] labels, double[] percents, Color[] colors)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (labels.Length == 0) return;

            int rowHeight = Math.Min(56, (bounds.Height - 10) / labels.Length);
            using (Font labelFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                for (int i = 0; i < labels.Length; i++)
                {
                    int y = bounds.Y + 8 + i * rowHeight;
                    TextRenderer.DrawText(g, labels[i], labelFont, new Point(bounds.X + 12, y), UiTheme.DarkGray);
                    string pct = "%" + percents[i].ToString("0");
                    Size pctSize = TextRenderer.MeasureText(pct, labelFont);
                    TextRenderer.DrawText(g, pct, labelFont, new Point(bounds.Right - 12 - pctSize.Width, y), colors[i % colors.Length]);

                    Rectangle track = new Rectangle(bounds.X + 12, y + 24, bounds.Width - 24, 10);
                    using (GraphicsPath path = UiHelper.RoundedRect(track, 5))
                    using (SolidBrush brush = new SolidBrush(UiTheme.GrayLight))
                        g.FillPath(brush, path);

                    int w = (int)(track.Width * Math.Max(0, Math.Min(100, percents[i])) / 100);
                    if (w > 2)
                    {
                        using (GraphicsPath path = UiHelper.RoundedRect(new Rectangle(track.X, track.Y, w, track.Height), 5))
                        using (SolidBrush brush = new SolidBrush(colors[i % colors.Length]))
                            g.FillPath(brush, path);
                    }
                }
            }
        }

        /// <summary>Veri yoksa ortada mesaj yazar.</summary>
        public static void DrawEmpty(Graphics g, Rectangle bounds, string message)
        {
            TextRenderer.DrawText(g, message, AxisFont, bounds, UiTheme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        #region Yardımcılar

        private static Rectangle PrepareArea(Graphics g, Rectangle bounds, double[] values)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // Sol tarafta eksen yazıları, altta tarih etiketleri için boşluk bırak
            return new Rectangle(bounds.X + 48, bounds.Y + 18, bounds.Width - 64, bounds.Height - 44);
        }

        private static void DrawGrid(Graphics g, Rectangle area, double max)
        {
            using (Pen gridPen = new Pen(UiTheme.Border) { DashStyle = DashStyle.Dash })
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = area.Bottom - area.Height * i / 4f;
                    g.DrawLine(gridPen, area.X, y, area.Right, y);
                    string text = FormatShort(max * i / 4);
                    Size size = TextRenderer.MeasureText(text, AxisFont);
                    TextRenderer.DrawText(g, text, AxisFont, new Point(area.X - size.Width - 4, (int)y - size.Height / 2), UiTheme.Muted);
                }
            }
        }

        /// <summary>Eksen için "yuvarlak" en büyük değer (ör. 8.450 -> 10.000).</summary>
        private static double NiceMax(double[] values)
        {
            double max = 0;
            foreach (double v in values) max = Math.Max(max, v);
            if (max <= 0) return 1;

            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(max)));
            double[] steps = { 1, 2, 2.5, 5, 10 };
            foreach (double s in steps)
                if (s * magnitude >= max) return s * magnitude;
            return 10 * magnitude;
        }

        private static string FormatShort(double value)
        {
            if (value >= 1000000) return (value / 1000000).ToString("0.#") + "M";
            if (value >= 1000) return (value / 1000).ToString("0.#") + "B";
            return value.ToString("0");
        }

        private static void DrawCenteredText(Graphics g, string text, Font font, Color color, float centerX, float y)
        {
            Size size = TextRenderer.MeasureText(text, font);
            TextRenderer.DrawText(g, text, font, new Point((int)(centerX - size.Width / 2f), (int)y), color);
        }

        private static GraphicsPath TopRoundedBar(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            if (r.Height < d || d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddLine(r.Right, r.Y + radius, r.Right, r.Bottom);
            path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
