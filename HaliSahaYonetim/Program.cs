using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Data;
using System.Threading.Tasks;
using System.Drawing;
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using HaliSahaYonetim.Forms;

namespace HaliSahaYonetim
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın başlangıç noktası. İlk olarak giriş ekranı açılır.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Tarih ve para biçimleri Türkçe olsun (29 Eylül 2026, ₺1.250)
            CultureInfo tr = new CultureInfo("tr-TR");
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;

            // Beklenmeyen bir hatada program kapanmasın, uyarı verip çalışmaya devam etsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Beklenmeyen bir hata oluştu, işlem tamamlanamadı.\n\n" + e.Exception.Message,
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!PrepareDatabase()) return;
            Application.Run(new FrmLogin());
        }

        /// <summary>
        /// Veritabanını hazırlar. İlk açılış birkaç saniye sürebildiği için küçük bir bekleme penceresi gösterir.
        /// </summary>
        private static bool PrepareDatabase()
        {
            Exception error = null;
            using (Form wait = new Form())
            {
                wait.Text = "Halı Saha Yönetim Sistemi";
                wait.FormBorderStyle = FormBorderStyle.None;
                wait.StartPosition = FormStartPosition.CenterScreen;
                wait.ClientSize = new Size(420, 120);
                wait.BackColor = UiTheme.Navy;
                wait.Controls.Add(new Label
                {
                    Text = "Veritabanı hazırlanıyor, lütfen bekleyin...",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11F)
                });
                wait.Shown += async (s, e) =>
                {
                    try { await Task.Run(() => DbInitializer.EnsureCreated()); }
                    catch (Exception ex) { error = ex; }
                    wait.Close();
                };
                wait.ShowDialog();
            }

            if (error == null) return true;
            MessageBox.Show("SQL Server veritabanına bağlanılamadı.\n\n" + error.Message +
                            "\n\nApp.config içindeki bağlantı cümlesini ve SQL Server LocalDB kurulumunu kontrol edin.",
                            "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
