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
    /// YENİ TAKIM (Diyalog)
    /// Kaydedilen takım; Takımlar sayfasında, müşteri ve rezervasyon formlarında hemen görünür.
    /// </summary>
    public partial class FrmAddTeam : Form
    {
        private static readonly string[] ColorNames = { "Yeşil", "Kırmızı", "Mavi", "Sarı", "Mor", "Turuncu", "Siyah" };
        private static readonly Color[] Colors =
        {
            Color.FromArgb(22, 163, 74), Color.FromArgb(220, 38, 38), Color.FromArgb(37, 99, 235), Color.FromArgb(234, 179, 8),
            Color.FromArgb(147, 51, 234), Color.FromArgb(234, 88, 12), Color.FromArgb(31, 41, 55)
        };

        public FrmAddTeam()
        {
            InitializeComponent();
        }

        private void FrmAddTeam_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            cmbJersey.Items.AddRange(ColorNames);
            cmbJersey.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtTeamName.Text.Trim();
            if (name.Length < 2)
            {
                UiHelper.ShowWarning("Lütfen takım adını girin.");
                txtTeamName.Focus();
                return;
            }
            if (DataService.GetTeams(null).Any(t => string.Equals(t.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            {
                UiHelper.ShowWarning("\"" + name + "\" adında bir takım zaten var.");
                txtTeamName.Focus();
                return;
            }
            if (txtCaptain.Text.Trim().Length < 3)
            {
                UiHelper.ShowWarning("Lütfen kaptanın adını girin.");
                txtCaptain.Focus();
                return;
            }
            if (!mtbPhone.MaskCompleted)
            {
                UiHelper.ShowWarning("Telefon numarasını eksiksiz girin.");
                mtbPhone.Focus();
                return;
            }

            DataService.AddTeam(new Team
            {
                Name = name,
                CaptainName = txtCaptain.Text.Trim(),
                CaptainPhone = mtbPhone.Text,
                PlayerCount = (int)numPlayers.Value,
                JerseyColor = Colors[cmbJersey.SelectedIndex]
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