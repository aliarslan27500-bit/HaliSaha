using System;
using System.Collections.Generic;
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
    /// RAPORLAR SAYFASI
    /// Tarih aralığı, saha ve ödeme yöntemine göre filtrelenen rapor kartları ve 3 grafik.
    /// Grafikler ek kütüphane olmadan ChartHelper ile Panel'lerin Paint olayında çizilir.
    /// </summary>
    public partial class FrmReports : Form
    {
        // Grafiklerde kullanılan hesaplanmış veriler
        private string[] dayLabels = new string[0];
        private double[] dailyCounts = new double[0];
        private double[] dailyIncome = new double[0];
        private string[] usageLabels = new string[0];
        private double[] usagePercents = new double[0];

        public FrmReports()
        {
            InitializeComponent();
        }

        private void FrmReports_Load(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-13);
            dtpEnd.Value = DateTime.Today;

            cmbField.Items.Add("Tüm Sahalar");
            foreach (Field f in DataService.GetFields()) cmbField.Items.Add(f);
            cmbField.SelectedIndex = 0;

            cmbMethod.Items.Add("Tüm Yöntemler");
            cmbMethod.Items.AddRange(PaymentMethods.All);
            cmbMethod.SelectedIndex = 0;

            GenerateReport();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                UiHelper.ShowWarning("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }
            GenerateReport();
        }

        private void GenerateReport()
        {
            DateTime start = dtpStart.Value.Date, end = dtpEnd.Value.Date;
            Field field = cmbField.SelectedItem as Field;
            string method = cmbMethod.SelectedIndex > 0 ? cmbMethod.Text : null;

            List<Reservation> reservations = DataService.GetReservationsBetween(start, end)
                .Where(r => !r.IsCancelled && (field == null || r.FieldId == field.Id)).ToList();
            Dictionary<int, Reservation> byId = reservations.ToDictionary(r => r.Id);

            // Ödenen tutarlar (rezervasyon tarihine göre)
            List<KeyValuePair<Reservation, decimal>> paid = DataService.GetAllPayments()
                .Where(p => p.Status == PaymentRecordStatus.Tamamlandi && byId.ContainsKey(p.ReservationId) && (method == null || p.Method == method))
                .Select(p => new KeyValuePair<Reservation, decimal>(byId[p.ReservationId], p.Amount)).ToList();

            decimal totalIncome = paid.Sum(x => x.Value);
            decimal average = reservations.Count > 0 ? reservations.Average(r => r.TotalPrice) : 0;

            var top = reservations.GroupBy(r => r.FieldName).OrderByDescending(g => g.Count()).FirstOrDefault();

            // --- Kartlar ---
            lblTotalReservationsValue.Text = reservations.Count.ToString();
            lblTotalReservationsDesc.Text = start.ToString("dd.MM") + " - " + end.ToString("dd.MM.yyyy");
            lblTotalIncomeValue.Text = UiHelper.Money(totalIncome);
            lblTotalIncomeDesc.Text = method == null ? "Tüm ödeme yöntemleri" : method + " ile";
            lblAverageFeeValue.Text = UiHelper.Money(average);
            lblTopFieldValue.Text = top != null ? top.Key : "-";
            lblTopFieldDesc.Text = top != null ? top.Count() + " rezervasyon" : "Veri yok";

            // --- Günlük veriler ---
            int days = (end - start).Days + 1;
            dayLabels = new string[days];
            dailyCounts = new double[days];
            dailyIncome = new double[days];
            for (int i = 0; i < days; i++)
            {
                DateTime d = start.AddDays(i);
                dayLabels[i] = d.ToString("dd.MM");
                dailyCounts[i] = reservations.Count(r => r.Date == d);
                dailyIncome[i] = (double)paid.Where(x => x.Key.Date == d).Sum(x => x.Value);
            }

            // --- Saha kullanım oranı: dolu saat / açık saat ---
            BusinessSettings s = DataService.GetSettings();
            int openHoursPerDay = s.CloseHour - s.OpenHour;
            List<Field> fields = DataService.GetFields().Where(f => field == null || f.Id == field.Id).ToList();
            usageLabels = fields.Select(f => f.Name + "  (" + f.FieldType + ")").ToArray();
            usagePercents = fields.Select(f =>
                100.0 * reservations.Where(r => r.FieldId == f.Id).Sum(r => r.DurationHours) / (days * openHoursPerDay)).ToArray();

            pnlChartDailyCanvas.Invalidate();
            pnlChartIncomeCanvas.Invalidate();
            pnlChartUsageCanvas.Invalidate();
        }

        #region Grafik çizimleri (Paint olayları)

        private void pnlChartDailyCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (dailyCounts.Length == 0) { ChartHelper.DrawEmpty(e.Graphics, pnlChartDailyCanvas.ClientRectangle, "Veri yok"); return; }
            ChartHelper.DrawBarChart(e.Graphics, pnlChartDailyCanvas.ClientRectangle, dayLabels, dailyCounts, UiTheme.Blue, dailyCounts.Length <= 16);
        }

        private void pnlChartIncomeCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (dailyIncome.Length == 0) { ChartHelper.DrawEmpty(e.Graphics, pnlChartIncomeCanvas.ClientRectangle, "Veri yok"); return; }
            ChartHelper.DrawLineChart(e.Graphics, pnlChartIncomeCanvas.ClientRectangle, dayLabels, dailyIncome, UiTheme.Green);
        }

        private void pnlChartUsageCanvas_Paint(object sender, PaintEventArgs e)
        {
            ChartHelper.DrawHorizontalBars(e.Graphics, pnlChartUsageCanvas.ClientRectangle, usageLabels, usagePercents,
                new[] { UiTheme.Green, UiTheme.Blue, UiTheme.Purple, UiTheme.Yellow });
        }

        /// <summary>Pencere boyutu değişince grafikler yeniden çizilsin.</summary>
        private void ChartCanvas_Resize(object sender, EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        #endregion

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = "Rapor_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder("Tarih;Rezervasyon Sayısı;Gelir\r\n");
                for (int i = 0; i < dayLabels.Length; i++)
                    sb.AppendLine(dayLabels[i] + ";" + dailyCounts[i] + ";" + dailyIncome[i].ToString("N2"));
                UiHelper.SaveCsv(dialog.FileName, sb.ToString());
            }
        }
    }
}
