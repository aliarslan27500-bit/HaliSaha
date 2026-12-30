using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// ANA FORM (KABUK)
    /// ┌─────────┬──────────────────────────────┐
    /// │         │ Üst bar (başlık, saat, profil)│
    /// │ Sidebar ├──────────────────────────────┤
    /// │ (menü)  │ pnlContent (sayfalar burada)  │
    /// └─────────┴──────────────────────────────┘
    /// Menüden seçilen sayfa (ör. FrmReservations) pnlContent içine yerleştirilir.
    /// Böylece uygulama tek pencerede çalışır ve her sayfa Designer'da ayrı düzenlenebilir.
    /// </summary>
    public partial class FrmMain : Form, IPageHost
    {
        private Form currentPage;
        private bool isLoggingOut;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            PageNavigator.Host = this;
            UiHelper.ApplyRoundedCorners(this);

            UpdateClock();
            timerClock.Start();
            RefreshHeader();
            OpenPage(new FrmDashboard());
        }

        #region Sayfa yönetimi

        /// <summary>Verilen formu içerik alanında açar. Önceki sayfa kapatılır.</summary>
        public void OpenPage(Form page)
        {
            // Geçiş efekti için eski sayfanın görüntüsünü al
            Bitmap oldShot = CaptureContent();

            if (currentPage != null)
            {
                currentPage.Close();
                currentPage.Dispose();
            }

            currentPage = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(page);

            lblPageTitle.Text = page.Text;
            lblBreadcrumb.Text = "Halı Saha  /  " + page.Text;
            HighlightMenu(page);

            page.Show();                              // Sayfanın Load olayı burada çalışır
            UiHelper.ApplyRoundedCorners(page);       // Tag = "card" olan panelleri yuvarlat
            RefreshHeader();

            if (oldShot != null) StartTransition(oldShot);
        }

        #endregion

        #region Sayfa geçiş efekti (yumuşak geçiş + hafif yukarı kayma)

        private const int TransitionMs = 280;
        private PictureBox transitionOverlay;
        private Timer transitionTimer;
        private Bitmap transitionOld, transitionNew;
        private System.Diagnostics.Stopwatch transitionClock;

        /// <summary>İçerik alanının o anki ekran görüntüsü (pencere küçültülmüşse null).</summary>
        private Bitmap CaptureContent()
        {
            EndTransition();
            if (currentPage == null || !Visible || WindowState == FormWindowState.Minimized ||
                pnlContent.Width <= 0 || pnlContent.Height <= 0) return null;

            try
            {
                Bitmap bmp = new Bitmap(pnlContent.Width, pnlContent.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                    g.CopyFromScreen(pnlContent.PointToScreen(Point.Empty), Point.Empty, pnlContent.Size);
                return bmp;
            }
            catch
            {
                return null;   // Ekran kilitliyse vb. efektsiz devam et
            }
        }

        private void StartTransition(Bitmap oldShot)
        {
            try
            {
                transitionNew = new Bitmap(pnlContent.Width, pnlContent.Height);
                using (Graphics g = Graphics.FromImage(transitionNew))
                using (Bitmap pageShot = new Bitmap(currentPage.Width, currentPage.Height))
                {
                    g.Clear(pnlContent.BackColor);
                    currentPage.DrawToBitmap(pageShot, new Rectangle(Point.Empty, currentPage.Size));
                    g.DrawImageUnscaled(pageShot, currentPage.Location);
                }
            }
            catch
            {
                oldShot.Dispose();
                return;
            }
            transitionOld = oldShot;

            // Dock kullanılmaz: pnlContent'in iç boşluğu (Padding) katmanı kaydırmasın
            transitionOverlay = new PictureBox
            {
                Bounds = new Rectangle(Point.Empty, pnlContent.Size),
                BackColor = pnlContent.BackColor
            };
            transitionOverlay.Paint += TransitionOverlay_Paint;
            pnlContent.Controls.Add(transitionOverlay);
            transitionOverlay.BringToFront();

            // Görüntüleri bir kez GDI tarafına hazırla: her karede hızlı AlphaBlend ile çizilir
            gdiOld = new GdiImage(transitionOld);
            gdiNew = new GdiImage(transitionNew);

            transitionClock = null;   // süre, ilk kare ekrana çizildiğinde başlar (başta sıçrama olmasın)
            NativeMethods.timeBeginPeriod(1);   // efekt süresince zamanlayıcı daha hassas → takılmasız kareler
            transitionTimer = new Timer { Interval = 8 };
            transitionTimer.Tick += (s, e) =>
            {
                if (transitionClock != null && transitionClock.ElapsedMilliseconds >= TransitionMs) EndTransition();
                else if (transitionOverlay != null) { transitionOverlay.Invalidate(); transitionOverlay.Update(); }
            };
            transitionTimer.Start();
        }

        private void TransitionOverlay_Paint(object sender, PaintEventArgs e)
        {
            if (gdiOld == null || gdiNew == null) return;
            if (transitionClock == null) transitionClock = System.Diagnostics.Stopwatch.StartNew();

            float t = Math.Min(1f, transitionClock.ElapsedMilliseconds / (float)TransitionMs);
            float fade = t * t * (3f - 2f * t);                     // yumuşak başla, yumuşak bitir
            float slide = 1f - (1f - t) * (1f - t) * (1f - t);      // kayma: sona doğru yavaşlar
            int offset = (int)Math.Round((1f - slide) * UiHelper.Dpi(12));

            IntPtr hdc = e.Graphics.GetHdc();
            try
            {
                NativeMethods.BitBlt(hdc, 0, 0, gdiOld.Width, gdiOld.Height, gdiOld.Dc, 0, 0, NativeMethods.SRCCOPY);
                NativeMethods.BLENDFUNCTION bf = new NativeMethods.BLENDFUNCTION
                {
                    BlendOp = 0, BlendFlags = 0, AlphaFormat = 0,
                    SourceConstantAlpha = (byte)Math.Round(fade * 255f)
                };
                NativeMethods.AlphaBlend(hdc, 0, offset, gdiNew.Width, gdiNew.Height - offset,
                                         gdiNew.Dc, 0, 0, gdiNew.Width, gdiNew.Height - offset, bf);
            }
            finally
            {
                e.Graphics.ReleaseHdc(hdc);
            }
        }

        private GdiImage gdiOld, gdiNew;

        /// <summary>Bir Bitmap'i GDI bellek DC'sine yükler (karelerde hızlı kopyalama için).</summary>
        private sealed class GdiImage : IDisposable
        {
            public readonly IntPtr Dc;
            public readonly int Width, Height;
            private readonly IntPtr hBitmap, oldObject;

            public GdiImage(Bitmap bmp)
            {
                Width = bmp.Width;
                Height = bmp.Height;
                hBitmap = bmp.GetHbitmap();
                Dc = NativeMethods.CreateCompatibleDC(IntPtr.Zero);
                oldObject = NativeMethods.SelectObject(Dc, hBitmap);
            }

            public void Dispose()
            {
                NativeMethods.SelectObject(Dc, oldObject);
                NativeMethods.DeleteDC(Dc);
                NativeMethods.DeleteObject(hBitmap);
            }
        }

        private static class NativeMethods
        {
            public const int SRCCOPY = 0x00CC0020;

            [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
            public struct BLENDFUNCTION
            {
                public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
            }

            [System.Runtime.InteropServices.DllImport("gdi32.dll")]
            public static extern bool BitBlt(IntPtr hdc, int x, int y, int w, int h, IntPtr src, int sx, int sy, int rop);

            [System.Runtime.InteropServices.DllImport("msimg32.dll")]
            public static extern bool AlphaBlend(IntPtr hdc, int x, int y, int w, int h,
                                                 IntPtr src, int sx, int sy, int sw, int sh, BLENDFUNCTION bf);

            [System.Runtime.InteropServices.DllImport("gdi32.dll")]
            public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

            [System.Runtime.InteropServices.DllImport("gdi32.dll")]
            public static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);

            [System.Runtime.InteropServices.DllImport("gdi32.dll")]
            public static extern bool DeleteDC(IntPtr hdc);

            [System.Runtime.InteropServices.DllImport("gdi32.dll")]
            public static extern bool DeleteObject(IntPtr obj);

            [System.Runtime.InteropServices.DllImport("winmm.dll")]
            public static extern uint timeBeginPeriod(uint ms);

            [System.Runtime.InteropServices.DllImport("winmm.dll")]
            public static extern uint timeEndPeriod(uint ms);
        }

        /// <summary>Efekti bitirir (veya hızlı tıklamada yarıda keser) ve geçici görüntüleri temizler.</summary>
        private void EndTransition()
        {
            if (transitionTimer != null)
            {
                transitionTimer.Stop();
                transitionTimer.Dispose();
                transitionTimer = null;
                NativeMethods.timeEndPeriod(1);
            }
            if (transitionOverlay != null)
            {
                pnlContent.Controls.Remove(transitionOverlay);
                transitionOverlay.Dispose();
                transitionOverlay = null;
            }
            if (gdiOld != null) { gdiOld.Dispose(); gdiOld = null; }
            if (gdiNew != null) { gdiNew.Dispose(); gdiNew = null; }
            if (transitionOld != null) { transitionOld.Dispose(); transitionOld = null; }
            if (transitionNew != null) { transitionNew.Dispose(); transitionNew = null; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            EndTransition();
            base.OnFormClosed(e);
        }

        /// <summary>Açık sayfaya göre menüdeki butonu vurgular, yeşil çizgiyi o butonun yanına taşır.</summary>
        private void HighlightMenu(Form page)
        {
            Button active = null;
            if (page is FrmDashboard) active = btnDashboard;
            else if (page is FrmReservations) active = btnReservations;
            else if (page is FrmCalendar) active = btnCalendar;
            else if (page is FrmFields) active = btnFields;
            else if (page is FrmCustomers) active = btnCustomers;
            else if (page is FrmTeams) active = btnTeams;
            else if (page is FrmPayments) active = btnPayments;
            else if (page is FrmReports) active = btnReports;
            else if (page is FrmIncome) active = btnIncome;
            else if (page is FrmSettings) active = btnSettings;

            Button[] menu = { btnDashboard, btnReservations, btnCalendar, btnFields, btnCustomers,
                              btnTeams, btnPayments, btnReports, btnIncome, btnSettings };

            foreach (Button b in menu)
            {
                bool isActive = b == active;
                b.BackColor = isActive ? UiTheme.NavyLight : UiTheme.Navy;
                b.ForeColor = isActive ? Color.White : Color.FromArgb(203, 213, 225);
                b.Font = new Font("Segoe UI", 10.5F, isActive ? FontStyle.Bold : FontStyle.Regular);
            }

            pnlMenuIndicator.Visible = active != null;
            if (active != null)
            {
                pnlMenuIndicator.Location = new Point(0, active.Top);
                pnlMenuIndicator.Height = active.Height;
                pnlMenuIndicator.BringToFront();
            }
        }

        /// <summary>Üst bardaki kullanıcı adını ve bildirim sayısını günceller.</summary>
        public void RefreshHeader()
        {
            AppUser user = DataService.CurrentUser;
            if (user != null)
            {
                lblProfileName.Text = user.FullName;
                lblProfileRole.Text = user.Role;
                lblAvatar.Text = user.FullName.Substring(0, 1).ToUpper();
            }

            int count = DataService.GetNotifications().Count(n => n.Time > DateTime.Now.AddDays(-1));
            lblNotificationCount.Text = count > 9 ? "9+" : count.ToString();
            lblNotificationCount.Visible = count > 0;
        }

        #endregion

        #region Menü butonları

        private void btnDashboard_Click(object sender, EventArgs e) { OpenPage(new FrmDashboard()); }
        private void btnReservations_Click(object sender, EventArgs e) { OpenPage(new FrmReservations()); }
        private void btnCalendar_Click(object sender, EventArgs e) { OpenPage(new FrmCalendar()); }
        private void btnFields_Click(object sender, EventArgs e) { OpenPage(new FrmFields()); }
        private void btnCustomers_Click(object sender, EventArgs e) { OpenPage(new FrmCustomers()); }
        private void btnTeams_Click(object sender, EventArgs e) { OpenPage(new FrmTeams()); }
        private void btnPayments_Click(object sender, EventArgs e) { OpenPage(new FrmPayments()); }
        private void btnReports_Click(object sender, EventArgs e) { OpenPage(new FrmReports()); }
        private void btnIncome_Click(object sender, EventArgs e) { OpenPage(new FrmIncome()); }
        private void btnSettings_Click(object sender, EventArgs e) { OpenPage(new FrmSettings()); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void Logout()
        {
            if (!UiHelper.Confirm("Oturumu kapatmak istediğinize emin misiniz?")) return;

            isLoggingOut = true;
            timerClock.Stop();
            PageNavigator.Host = null;
            DataService.Logout();
            Close();   // FrmLogin tekrar görünür
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isLoggingOut) return;

            // Sağ üstteki X ile kapatılıyorsa onay iste
            if (!UiHelper.Confirm("Uygulamadan çıkmak istiyor musunuz?"))
                e.Cancel = true;
        }

        #endregion

        #region Üst bar: saat, bildirimler, profil menüsü

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd") + "\n" + DateTime.Now.ToString("HH:mm:ss");
        }

        /// <summary>Zil butonuna basınca son bildirimler açılır menü olarak gösterilir.</summary>
        private void btnNotifications_Click(object sender, EventArgs e)
        {
            cmsNotifications.Items.Clear();
            foreach (Notification n in DataService.GetNotifications().Take(8))
            {
                string icon = n.Type == NotificationType.Warning ? "⚠" : (n.Type == NotificationType.Info ? "ℹ" : "🔔");
                ToolStripMenuItem item = new ToolStripMenuItem(icon + "  " + n.Message + "   (" + Controls_TimeAgo(n.Time) + ")");
                cmsNotifications.Items.Add(item);
            }
            if (cmsNotifications.Items.Count == 0) cmsNotifications.Items.Add("Bildirim yok");

            cmsNotifications.Show(btnNotifications, new Point(btnNotifications.Width - 360, btnNotifications.Height + 4));
        }

        private static string Controls_TimeAgo(DateTime time)
        {
            return HaliSahaYonetim.Controls.NotificationItem.TimeAgo(time);
        }

        private void pnlProfile_Click(object sender, EventArgs e)
        {
            cmsProfile.Show(pnlProfile, new Point(0, pnlProfile.Height + 4));
        }

        private void pnlProfile_MouseEnter(object sender, EventArgs e)
        {
            pnlProfile.BackColor = UiTheme.Background;
        }

        private void pnlProfile_MouseLeave(object sender, EventArgs e)
        {
            if (!pnlProfile.ClientRectangle.Contains(pnlProfile.PointToClient(Cursor.Position)))
                pnlProfile.BackColor = Color.White;
        }

        private void tsmiProfile_Click(object sender, EventArgs e) { OpenPage(new FrmProfile()); }
        private void tsmiSettings_Click(object sender, EventArgs e) { OpenPage(new FrmSettings()); }
        private void tsmiLogout_Click(object sender, EventArgs e) { Logout(); }

        #endregion
    }
}
