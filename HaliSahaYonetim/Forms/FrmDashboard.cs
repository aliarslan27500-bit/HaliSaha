using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HaliSahaYonetim.Controls;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// ANA SAYFA (DASHBOARD)
    /// 4 istatistik kartı, saha durum kartları, bugünkü rezervasyonlar tablosu ve bildirimler.
    /// </summary>
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvToday, "colStatus", "colPayment");
            UiHelper.StyleActionColumns(dgvToday, colAction);

            LoadAll();
        }

        private void LoadAll()
        {
            LoadStats();
            LoadFieldStatus();
            LoadTodayReservations();
            LoadNotifications();
        }

        #region İstatistik kartları

        private void LoadStats()
        {
            List<Reservation> today = DataService.GetTodayReservations().Where(r => !r.IsCancelled).ToList();
            int yesterday = DataService.GetReservations(DateTime.Today.AddDays(-1), null, null, null, null).Count(r => !r.IsCancelled);

            List<Field> fields = DataService.GetFields();
            int busy = fields.Count(f => DataService.GetFieldStatusNow(f) == FieldStatus.Dolu);
            int available = fields.Count(f => DataService.GetFieldStatusNow(f) == FieldStatus.Musait);
            int maintenance = fields.Count(f => f.IsUnderMaintenance);

            decimal todayIncome = DataService.GetAllPayments()
                .Where(p => p.Status == PaymentRecordStatus.Tamamlandi && p.Date.Date == DateTime.Today)
                .Sum(p => p.Amount);

            int diff = today.Count - yesterday;
            lblTodayReservationsValue.Text = today.Count.ToString();
            lblTodayReservationsDesc.Text = (diff >= 0 ? "▲ Dünden +" : "▼ Dünden ") + diff + " rezervasyon";
            lblTodayReservationsDesc.ForeColor = diff >= 0 ? UiTheme.Green : UiTheme.Red;

            lblBusyFieldsValue.Text = busy.ToString();
            lblBusyFieldsDesc.Text = "Şu anda oyun oynanıyor";

            lblAvailableFieldsValue.Text = available.ToString();
            lblAvailableFieldsDesc.Text = maintenance > 0 ? maintenance + " saha bakımda" : "Hemen kiralanabilir";

            lblTodayIncomeValue.Text = UiHelper.Money(todayIncome);
        }

        #endregion

        #region Saha durum kartları

        private void LoadFieldStatus()
        {
            tlpFieldStatus.SuspendLayout();
            tlpFieldStatus.Controls.Clear();

            List<Field> fields = DataService.GetFields().Take(4).ToList();
            for (int i = 0; i < fields.Count; i++)
            {
                FieldStatusCard card = new FieldStatusCard(fields[i]);
                if (i == fields.Count - 1) card.Margin = new Padding(0);
                tlpFieldStatus.Controls.Add(card, i, 0);
            }
            tlpFieldStatus.ResumeLayout();
        }

        #endregion

        #region Bugünkü rezervasyonlar

        private void LoadTodayReservations()
        {
            List<Reservation> list = DataService.GetTodayReservations();

            dgvToday.Rows.Clear();
            foreach (Reservation r in list)
            {
                int i = dgvToday.Rows.Add(r.TimeText, r.FieldName, r.CustomerName, r.TeamName, r.Phone,
                                          r.Status, r.PaymentStatus, "👁");
                dgvToday.Rows[i].Tag = r;
            }
            dgvToday.ClearSelection();
            lblTodayCount.Text = list.Count + " kayıt";
        }

        /// <summary>"👁" kolonuna tıklanınca rezervasyon detayı açılır.</summary>
        private void dgvToday_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index) return;

            Reservation r = dgvToday.Rows[e.RowIndex].Tag as Reservation;
            if (r == null) return;

            using (FrmAddReservation frm = new FrmAddReservation(r, true))
                frm.ShowDialog(this);
        }

        #endregion

        #region Bildirimler

        private void LoadNotifications()
        {
            flpNotifications.SuspendLayout();
            flpNotifications.Controls.Clear();

            int width = flpNotifications.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            foreach (Notification n in DataService.GetNotifications().Take(10))
                flpNotifications.Controls.Add(new NotificationItem(n, width));

            flpNotifications.ResumeLayout();
        }

        #endregion

        #region Butonlar

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            using (FrmAddReservation frm = new FrmAddReservation())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAll();
                    PageNavigator.RefreshHeader();
                }
            }
        }

        private void btnQuickCalendar_Click(object sender, EventArgs e)
        {
            PageNavigator.Open(new FrmCalendar());
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            PageNavigator.Open(new FrmReservations());
        }

        #endregion
    }
}
