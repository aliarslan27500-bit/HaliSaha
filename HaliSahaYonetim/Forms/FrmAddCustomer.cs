using System;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// YENİ MÜŞTERİ / MÜŞTERİ DÜZENLE (Diyalog)
    /// </summary>
    public partial class FrmAddCustomer : Form
    {
        private readonly Customer editing;

        public FrmAddCustomer()
        {
            InitializeComponent();
        }

        public FrmAddCustomer(Customer customer) : this()
        {
            editing = customer;
        }

        private void FrmAddCustomer_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);

            cmbTeam.Items.Add("-");
            foreach (Team t in DataService.GetTeams(null)) cmbTeam.Items.Add(t.Name);
            cmbTeam.SelectedIndex = 0;

            if (editing != null)
            {
                Text = "Müşteri Düzenle";
                lblHeaderTitle.Text = "Müşteri Düzenle  #" + editing.Id;
                lblHeaderIcon.Text = "✏";
                txtFullName.Text = editing.FullName;
                mtbPhone.Text = editing.Phone;
                txtEmail.Text = editing.Email;
                cmbTeam.Text = editing.TeamName;
                chkActive.Checked = editing.IsActive;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim().Length < 3)
            {
                UiHelper.ShowWarning("Ad soyad en az 3 karakter olmalıdır.");
                txtFullName.Focus();
                return;
            }
            if (!mtbPhone.MaskCompleted)
            {
                UiHelper.ShowWarning("Telefon numarasını eksiksiz girin.");
                mtbPhone.Focus();
                return;
            }
            if (txtEmail.Text.Trim().Length > 0 && !txtEmail.Text.Contains("@"))
            {
                UiHelper.ShowWarning("Geçerli bir e-posta adresi girin.");
                txtEmail.Focus();
                return;
            }

            Customer c = new Customer
            {
                Id = editing != null ? editing.Id : 0,
                FullName = txtFullName.Text.Trim(),
                Phone = mtbPhone.Text,
                Email = txtEmail.Text.Trim(),
                TeamName = string.IsNullOrWhiteSpace(cmbTeam.Text) ? "-" : cmbTeam.Text.Trim(),
                IsActive = chkActive.Checked,
                CreatedDate = editing != null ? editing.CreatedDate : DateTime.Today
            };

            if (editing == null) DataService.AddCustomer(c);
            else DataService.UpdateCustomer(c);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
