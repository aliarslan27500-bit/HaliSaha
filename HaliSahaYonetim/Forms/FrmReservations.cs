using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// REZERVASYONLAR SAYFASI
    /// Üstte filtre alanı (tarih, saha, saat, durum, müşteri arama), altta rezervasyon tablosu.
    /// Tablodaki 👁 ✏ 🗑 simgeleri ile görüntüleme, düzenleme ve silme yapılır.
    /// </summary>
    public partial class FrmReservations : Form
    {
        private bool isLoading;

        public FrmReservations()
        {
            InitializeComponent();
        }

        private void FrmReservations_Load(object sender, EventArgs e)
        {
            isLoading = true;

            UiHelper.StyleGrid(dgvReservations, "colStatus", "colPayment");
            UiHelper.AlignRight(colFee);
            UiHelper.StyleActionColumns(dgvReservations, colView, colEdit, colDelete);
            UiHelper.SetPlaceholder(txtSearch, "Ad, takım veya telefon...");

            cmbField.Items.Add("Tüm Sahalar");
            foreach (Field f in DataService.GetFields()) cmbField.Items.Add(f);
            cmbField.SelectedIndex = 0;

            BusinessSettings s = DataService.GetSettings();
            cmbTime.Items.Add("Tüm Saatler");
            for (int h = s.OpenHour; h < s.CloseHour; h++) cmbTime.Items.Add(Reservation.HourText(h));
            cmbTime.SelectedIndex = 0;

            cmbStatus.Items.Add("Tüm Durumlar");
            cmbStatus.Items.AddRange(ReservationStatus.All);
            cmbStatus.SelectedIndex = 0;

            dtpDate.Value = DateTime.Today;
            dtpDate.Checked = true;   // Tarih kutusunun işareti kaldırılırsa tüm tarihler listelenir

            isLoading = false;
            LoadReservations();
        }

        /// <summary>Filtrelere göre tabloyu doldurur.</summary>
        private void LoadReservations()
        {
            DateTime? date = dtpDate.Checked ? dtpDate.Value.Date : (DateTime?)null;
            Field field = cmbField.SelectedItem as Field;
            int? hour = cmbTime.SelectedIndex > 0 ? int.Parse(cmbTime.Text.Substring(0, 2)) : (int?)null;
            string status = cmbStatus.SelectedIndex > 0 ? cmbStatus.Text : null;

            List<Reservation> list = DataService.GetReservations(date, field != null ? field.Id : (int?)null, hour, status, txtSearch.Text);

            dgvReservations.Rows.Clear();
            foreach (Reservation r in list)
            {
                int i = dgvReservations.Rows.Add(r.Id, r.Date.ToString("dd.MM.yy"), r.TimeText, r.FieldName, r.CustomerName,
                    r.TeamName, r.Phone, UiHelper.Money(r.TotalPrice), r.PaymentStatus, r.Status, "👁", "✏", "🗑");
                dgvReservations.Rows[i].Tag = r;
            }
            dgvReservations.ClearSelection();

            lblResultCount.Text = list.Count + " kayıt";
            lblChipConfirmed.Text = "Onaylı: " + list.Count(r => r.Status == ReservationStatus.Onaylandi);
            lblChipPending.Text = "Bekleyen: " + list.Count(r => r.Status == ReservationStatus.Bekliyor);
            lblChipCancelled.Text = "İptal: " + list.Count(r => r.Status == ReservationStatus.Iptal);
        }

        /// <summary>Tüm filtre kontrolleri bu olayı kullanır.</summary>
        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!isLoading) LoadReservations();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            isLoading = true;
            cmbField.SelectedIndex = 0;
            cmbTime.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtSearch.Clear();
            dtpDate.Value = DateTime.Today;
            dtpDate.Checked = true;
            isLoading = false;
            LoadReservations();
        }

        #region Tablo işlemleri (👁 ✏ 🗑)

        private void dgvReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Reservation r = dgvReservations.Rows[e.RowIndex].Tag as Reservation;
            if (r == null) return;

            if (e.ColumnIndex == colView.Index) ShowReservation(r, true);
            else if (e.ColumnIndex == colEdit.Index) ShowReservation(r, false);
            else if (e.ColumnIndex == colDelete.Index) DeleteReservation(r);
        }

        private void dgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex >= colView.Index) return;   // simge sütunları tek tıkla çalışır
            Reservation r = dgvReservations.Rows[e.RowIndex].Tag as Reservation;
            if (r != null) ShowReservation(r, true);
        }

        private void ShowReservation(Reservation r, bool readOnly)
        {
            using (FrmAddReservation frm = new FrmAddReservation(r, readOnly))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReservations();
                    PageNavigator.RefreshHeader();
                }
            }
        }

        private void DeleteReservation(Reservation r)
        {
            string message = "#" + r.Id + " numaralı rezervasyon silinecek:\n\n" +
                             r.Date.ToString("dd.MM.yyyy") + "  " + r.TimeText + "  •  " + r.FieldName + "\n" +
                             r.CustomerName + "\n\nEmin misiniz?";
            if (!UiHelper.Confirm(message)) return;

            DataService.DeleteReservation(r.Id);
            LoadReservations();
            PageNavigator.RefreshHeader();
        }

        #endregion

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            using (FrmAddReservation frm = new FrmAddReservation())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReservations();
                    PageNavigator.RefreshHeader();
                }
            }
        }
    }
}
