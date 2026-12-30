using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// ÖDEMELER SAYFASI
    /// Üstte ödeme istatistikleri, ortada filtreler, altta ödeme hareketleri tablosu.
    /// Bekleyen ödemelerde "Tahsil Et" tıklanınca ödeme yöntemi seçilip ödeme tamamlanır (simülasyon).
    /// </summary>
    public partial class FrmPayments : Form
    {
        private bool isLoading;

        public FrmPayments()
        {
            InitializeComponent();
        }

        private void FrmPayments_Load(object sender, EventArgs e)
        {
            isLoading = true;
            UiHelper.StyleGrid(dgvPayments, "colStatus");
            UiHelper.AlignRight(colAmount);
            colAction.DefaultCellStyle.ForeColor = UiTheme.Green;
            colAction.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline);
            UiHelper.SetPlaceholder(txtSearch, "Müşteri veya işlem no ara...");

            cmbMethod.Items.Add("Tüm Yöntemler");
            cmbMethod.Items.AddRange(PaymentMethods.All);
            cmbMethod.SelectedIndex = 0;

            cmbStatus.Items.Add("Tüm Durumlar");
            cmbStatus.Items.AddRange(PaymentRecordStatus.All);
            cmbStatus.SelectedIndex = 0;
            isLoading = false;

            LoadAll();
        }

        private void LoadAll()
        {
            LoadStats();
            LoadPayments();
        }

        private void LoadStats()
        {
            List<Payment> all = DataService.GetAllPayments();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            decimal today = all.Where(p => p.Status == PaymentRecordStatus.Tamamlandi && p.Date.Date == DateTime.Today).Sum(p => p.Amount);
            decimal pending = all.Where(p => p.Status == PaymentRecordStatus.Bekliyor).Sum(p => p.Amount);
            int pendingCount = all.Count(p => p.Status == PaymentRecordStatus.Bekliyor);
            List<Payment> month = all.Where(p => p.Date >= monthStart).ToList();
            decimal monthly = month.Where(p => p.Status == PaymentRecordStatus.Tamamlandi).Sum(p => p.Amount);

            lblTodayPaymentValue.Text = UiHelper.Money(today);
            lblPendingPaymentValue.Text = UiHelper.Money(pending);
            lblPendingPaymentDesc.Text = pendingCount + " ödeme tahsil edilmeyi bekliyor";
            lblMonthlyIncomeValue.Text = UiHelper.Money(monthly);
            lblMonthlyIncomeDesc.Text = DateTime.Today.ToString("MMMM yyyy") + " tahsilatı";
            lblTransactionCountValue.Text = month.Count.ToString();
        }

        private void LoadPayments()
        {
            if (isLoading) return;

            string method = cmbMethod.SelectedIndex > 0 ? cmbMethod.Text : null;
            string status = cmbStatus.SelectedIndex > 0 ? cmbStatus.Text : null;
            List<Payment> list = DataService.GetPayments(method, status, txtSearch.Text);

            dgvPayments.Rows.Clear();
            foreach (Payment p in list.Take(500))   // Çok fazla satır ekranı yavaşlatmasın
            {
                int i = dgvPayments.Rows.Add(p.TransactionNo, p.Date.ToString("dd.MM.yyyy HH:mm"), p.CustomerName,
                    p.ReservationText, UiHelper.Money(p.Amount), p.Method, p.Status,
                    p.Status == PaymentRecordStatus.Bekliyor ? "Tahsil Et" : "");
                dgvPayments.Rows[i].Tag = p;
            }
            dgvPayments.ClearSelection();
            lblPaymentCount.Text = list.Count + " işlem  •  " + UiHelper.Money(list.Sum(p => p.Amount));
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadPayments();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPayments();
        }

        /// <summary>"Tahsil Et" tıklanınca ödeme yöntemi seçimi için küçük menü açılır.</summary>
        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index) return;
            Payment p = dgvPayments.Rows[e.RowIndex].Tag as Payment;
            if (p == null || p.Status != PaymentRecordStatus.Bekliyor) return;

            ContextMenuStrip menu = new ContextMenuStrip { Font = new Font("Segoe UI", 9.5F) };
            menu.Items.Add("Ödeme yöntemini seçin:").Enabled = false;
            foreach (string m in PaymentMethods.All)
            {
                string method = m;
                menu.Items.Add(method, null, (s, args) =>
                {
                    DataService.CompletePayment(p, method);
                    UiHelper.ShowInfo("Ödeme tahsil edildi.\n\n" + p.CustomerName + "  •  " + UiHelper.Money(p.Amount) + "  •  " + method);
                    LoadAll();
                    PageNavigator.RefreshHeader();
                });
            }

            Rectangle cell = dgvPayments.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            menu.Show(dgvPayments, new Point(cell.Left, cell.Bottom));
        }

        /// <summary>Tablodaki kayıtları Excel'de açılabilen CSV dosyasına kaydeder.</summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = "Odemeler_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder("İşlem No;Tarih;Müşteri;Rezervasyon;Tutar;Ödeme Yöntemi;Durum\r\n");
                foreach (DataGridViewRow row in dgvPayments.Rows)
                {
                    Payment p = (Payment)row.Tag;
                    sb.AppendLine(string.Join(";", p.TransactionNo, p.Date.ToString("dd.MM.yyyy HH:mm"), p.CustomerName,
                        p.ReservationText, p.Amount.ToString("N2"), p.Method, p.Status));
                }
                UiHelper.SaveCsv(dialog.FileName, sb.ToString());
            }
        }
    }
}
