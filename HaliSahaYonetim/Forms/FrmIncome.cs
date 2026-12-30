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
    /// GELİR TAKİBİ
    /// Günlük / Haftalık / Aylık / Yıllık seçimine göre gelir özetleri, grafik ve dönem tablosu.
    ///   Günlük   : son 14 gün, her çubuk 1 gün
    ///   Haftalık : son 8 hafta, her çubuk 1 hafta
    ///   Aylık    : son 6 ay, her çubuk 1 ay
    ///   Yıllık   : bu yılın ayları
    /// </summary>
    public partial class FrmIncome : Form
    {
        /// <summary>Bir dönemin (gün / hafta / ay) hesaplanmış bilgileri.</summary>
        private class PeriodRow
        {
            public string Label;
            public DateTime Start;
            public DateTime End;
            public int Count;
            public decimal Paid;
            public decimal Pending;
            public int Cancelled;
        }

        private List<PeriodRow> rows = new List<PeriodRow>();

        public FrmIncome()
        {
            InitializeComponent();
        }

        private void FrmIncome_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvIncome);
            UiHelper.AlignRight(colPaid, colPendingAmount);
            colCount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCancelled.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            LoadIncome();
        }

        private void rbPeriod_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            if (rb.Checked) LoadIncome();
        }

        private void LoadIncome()
        {
            // Seçili dönem butonunu yeşil göster
            foreach (RadioButton rb in new[] { rbDaily, rbWeekly, rbMonthly, rbYearly })
            {
                rb.BackColor = rb.Checked ? UiTheme.Green : UiTheme.Background;
                rb.ForeColor = rb.Checked ? Color.White : UiTheme.DarkGray;
            }

            rows = BuildPeriods();
            List<Reservation> all = DataService.GetReservationsBetween(rows.First().Start, rows.Last().End);

            foreach (PeriodRow p in rows)
            {
                List<Reservation> list = all.Where(r => r.Date >= p.Start && r.Date <= p.End).ToList();
                p.Count = list.Count(r => !r.IsCancelled);
                p.Cancelled = list.Count(r => r.IsCancelled);
                p.Paid = list.Where(r => !r.IsCancelled && r.PaymentStatus == PaymentStatus.Odendi).Sum(r => r.TotalPrice)
                       + list.Where(r => !r.IsCancelled && r.PaymentStatus == PaymentStatus.Kismi).Sum(r => r.TotalPrice / 2);
                p.Pending = list.Where(r => !r.IsCancelled && r.PaymentStatus == PaymentStatus.Odenmedi).Sum(r => r.TotalPrice)
                          + list.Where(r => !r.IsCancelled && r.PaymentStatus == PaymentStatus.Kismi).Sum(r => r.TotalPrice / 2);
            }

            // Kartlar
            decimal paid = rows.Sum(r => r.Paid), pending = rows.Sum(r => r.Pending);
            int cancelled = rows.Sum(r => r.Cancelled);
            decimal cancelledAmount = all.Where(r => r.IsCancelled).Sum(r => r.TotalPrice);

            lblTotalIncomeValue.Text = UiHelper.Money(paid + pending);
            lblTotalIncomeDesc.Text = rows.Sum(r => r.Count) + " rezervasyon (iptaller hariç)";
            lblPaidValue.Text = UiHelper.Money(paid);
            lblPaidDesc.Text = (paid + pending) > 0 ? "Toplamın %" + (paid * 100 / (paid + pending)).ToString("0") + "'i tahsil edildi" : "Tahsil edildi";
            lblPendingValue.Text = UiHelper.Money(pending);
            lblCancelledValue.Text = cancelled.ToString();
            lblCancelledDesc.Text = "rezervasyon  •  " + UiHelper.Money(cancelledAmount) + " kayıp";

            lblPeriodRange.Text = "▦  " + rows.First().Start.ToString("dd.MM.yyyy") + "  -  " + rows.Last().End.ToString("dd.MM.yyyy");

            // Tablo (en yeni dönem en üstte)
            dgvIncome.Rows.Clear();
            foreach (PeriodRow p in Enumerable.Reverse(rows))
                dgvIncome.Rows.Add(p.Label, p.Count, UiHelper.Money(p.Paid), UiHelper.Money(p.Pending), p.Cancelled);
            dgvIncome.ClearSelection();

            pnlIncomeCanvas.Invalidate();
        }

        /// <summary>Seçilen filtreye göre dönem listesi oluşturur.</summary>
        private List<PeriodRow> BuildPeriods()
        {
            List<PeriodRow> list = new List<PeriodRow>();
            DateTime today = DateTime.Today;

            if (rbDaily.Checked)
            {
                for (int i = 13; i >= 0; i--)
                {
                    DateTime d = today.AddDays(-i);
                    list.Add(new PeriodRow { Label = d.ToString("dd.MM ddd"), Start = d, End = d });
                }
            }
            else if (rbWeekly.Checked)
            {
                DateTime monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
                for (int i = 7; i >= 0; i--)
                {
                    DateTime s = monday.AddDays(-7 * i);
                    list.Add(new PeriodRow { Label = s.ToString("dd.MM") + " haftası", Start = s, End = s.AddDays(6) });
                }
            }
            else if (rbMonthly.Checked)
            {
                DateTime first = new DateTime(today.Year, today.Month, 1);
                for (int i = 5; i >= 0; i--)
                {
                    DateTime s = first.AddMonths(-i);
                    list.Add(new PeriodRow { Label = s.ToString("MMMM yyyy"), Start = s, End = s.AddMonths(1).AddDays(-1) });
                }
            }
            else
            {
                for (int m = 1; m <= 12; m++)
                {
                    DateTime s = new DateTime(today.Year, m, 1);
                    list.Add(new PeriodRow { Label = s.ToString("MMMM"), Start = s, End = s.AddMonths(1).AddDays(-1) });
                }
            }
            return list;
        }

        private void pnlIncomeCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (rows.Count == 0) return;
            string[] labels = rows.Select(r => rbDaily.Checked ? r.Start.ToString("dd.MM") : (rbWeekly.Checked ? r.Start.ToString("dd.MM") : r.Start.ToString("MMM"))).ToArray();
            double[] values = rows.Select(r => (double)(r.Paid + r.Pending)).ToArray();
            ChartHelper.DrawBarChart(e.Graphics, pnlIncomeCanvas.ClientRectangle, labels, values, UiTheme.Green, values.Length <= 14);
        }

        private void pnlIncomeCanvas_Resize(object sender, EventArgs e)
        {
            pnlIncomeCanvas.Invalidate();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = "GelirTakibi_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder("Dönem;Rezervasyon;Ödenen;Bekleyen;İptal\r\n");
                foreach (PeriodRow p in rows)
                    sb.AppendLine(p.Label + ";" + p.Count + ";" + p.Paid.ToString("N2") + ";" + p.Pending.ToString("N2") + ";" + p.Cancelled);
                UiHelper.SaveCsv(dialog.FileName, sb.ToString());
            }
        }
    }
}
