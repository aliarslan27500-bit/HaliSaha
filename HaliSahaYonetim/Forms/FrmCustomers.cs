using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// MÜŞTERİLER SAYFASI
    /// Arama, durum filtresi, müşteri tablosu. ✏ düzenle, 🗑 sil.
    /// Toplam rezervasyon / harcama / son rezervasyon bilgileri rezervasyonlardan hesaplanır.
    /// </summary>
    public partial class FrmCustomers : Form
    {
        private bool isLoading;

        public FrmCustomers()
        {
            InitializeComponent();
        }

        private void FrmCustomers_Load(object sender, EventArgs e)
        {
            isLoading = true;
            UiHelper.StyleGrid(dgvCustomers, "colStatus");
            UiHelper.AlignRight(colTotalSpent);
            UiHelper.StyleActionColumns(dgvCustomers, colEdit, colDelete);
            colTotalReservations.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            UiHelper.SetPlaceholder(txtSearch, "Müşteri adı veya telefon ara...");

            cmbStatusFilter.Items.AddRange(new object[] { "Tüm Müşteriler", "Aktif", "Pasif" });
            cmbStatusFilter.SelectedIndex = 0;
            isLoading = false;

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            if (isLoading) return;

            List<Customer> customers = DataService.GetCustomers(txtSearch.Text);
            if (cmbStatusFilter.SelectedIndex == 1) customers = customers.FindAll(c => c.IsActive);
            if (cmbStatusFilter.SelectedIndex == 2) customers = customers.FindAll(c => !c.IsActive);

            dgvCustomers.Rows.Clear();
            foreach (Customer c in customers)
            {
                int count;
                decimal spent;
                DateTime? last;
                DataService.GetCustomerStats(c, out count, out spent, out last);

                int i = dgvCustomers.Rows.Add(c.Id, c.FullName, c.Phone, c.Email, c.TeamName, count,
                    UiHelper.Money(spent), last.HasValue ? last.Value.ToString("dd.MM.yyyy") : "-",
                    c.IsActive ? "Aktif" : "Pasif", "✏", "🗑");
                dgvCustomers.Rows[i].Tag = c;
            }
            dgvCustomers.ClearSelection();
            lblCustomerCount.Text = customers.Count + " müşteri";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Customer c = dgvCustomers.Rows[e.RowIndex].Tag as Customer;
            if (c == null) return;

            if (e.ColumnIndex == colEdit.Index)
            {
                using (FrmAddCustomer frm = new FrmAddCustomer(c))
                    if (frm.ShowDialog(this) == DialogResult.OK) LoadCustomers();
            }
            else if (e.ColumnIndex == colDelete.Index)
            {
                if (!UiHelper.Confirm("\"" + c.FullName + "\" isimli müşteri silinecek. Emin misiniz?")) return;
                DataService.DeleteCustomer(c.Id);
                LoadCustomers();
            }
        }

        private void btnNewCustomer_Click(object sender, EventArgs e)
        {
            using (FrmAddCustomer frm = new FrmAddCustomer())
                if (frm.ShowDialog(this) == DialogResult.OK) LoadCustomers();
        }
    }
}
