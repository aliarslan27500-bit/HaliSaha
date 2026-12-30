using System;
using System.Linq;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// YENİ SAHA (Diyalog)
    /// Kaydedilen saha; Sahalar, Takvim, Ayarlar ve rezervasyon formunda hemen görünür.
    /// </summary>
    public partial class FrmAddField : Form
    {
        public FrmAddField()
        {
            InitializeComponent();
        }

        private void FrmAddField_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            cmbFieldType.Items.AddRange(new object[] { "5+1 Kişilik", "6+1 Kişilik", "7+1 Kişilik", "8+1 Kişilik" });
            cmbFieldType.SelectedIndex = 2;
            txtFieldName.Text = "Saha " + (DataService.GetFields().Count + 1);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtFieldName.Text.Trim();
            if (name.Length < 2)
            {
                UiHelper.ShowWarning("Lütfen saha adını girin.");
                txtFieldName.Focus();
                return;
            }
            if (DataService.GetFields().Any(f => string.Equals(f.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            {
                UiHelper.ShowWarning("\"" + name + "\" adında bir saha zaten var.");
                txtFieldName.Focus();
                return;
            }

            DataService.AddField(new Field
            {
                Name = name,
                FieldType = cmbFieldType.Text,
                HourlyPrice = numDayPrice.Value,
                NightPrice = numNightPrice.Value,
                IsIndoor = chkIndoor.Checked,
                HasLighting = chkLighting.Checked,
                IsUnderMaintenance = chkMaintenance.Checked,
                Description = txtDescription.Text.Trim()
            });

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