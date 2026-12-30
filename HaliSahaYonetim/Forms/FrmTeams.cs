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
    /// TAKIMLAR SAYFASI
    /// Takımlar TeamCard (Controls klasörü) kartları ile gösterilir. Arama ve sıralama yapılabilir.
    /// </summary>
    public partial class FrmTeams : Form
    {
        private bool isLoading;

        public FrmTeams()
        {
            InitializeComponent();
        }

        private void FrmTeams_Load(object sender, EventArgs e)
        {
            isLoading = true;
            UiHelper.SetPlaceholder(txtSearch, "Takım veya kaptan ara...");
            cmbSort.Items.AddRange(new object[] { "Ada göre (A-Z)", "Galibiyete göre", "Maç sayısına göre", "Galibiyet oranına göre" });
            cmbSort.SelectedIndex = 0;
            isLoading = false;
            LoadTeams();
        }

        private void LoadTeams()
        {
            if (isLoading) return;

            List<Team> teams = DataService.GetTeams(txtSearch.Text);
            switch (cmbSort.SelectedIndex)
            {
                case 1: teams = teams.OrderByDescending(t => t.Wins).ToList(); break;
                case 2: teams = teams.OrderByDescending(t => t.TotalMatches).ToList(); break;
                case 3: teams = teams.OrderByDescending(t => t.WinRate).ToList(); break;
                default: teams = teams.OrderBy(t => t.Name).ToList(); break;
            }

            flpTeams.SuspendLayout();
            flpTeams.Controls.Clear();
            foreach (Team t in teams)
            {
                TeamCard card = new TeamCard(t);
                card.DetailClicked += TeamCard_DetailClicked;
                flpTeams.Controls.Add(card);
            }
            flpTeams.ResumeLayout();

            lblTeamCount.Text = teams.Count + " takım";
        }

        private void TeamCard_DetailClicked(object sender, EventArgs e)
        {
            Team t = ((TeamCard)sender).Team;
            string message = t.Name + "\n\n" +
                             "Kaptan: " + t.CaptainName + "  (" + t.CaptainPhone + ")\n" +
                             "Oyuncu sayısı: " + t.PlayerCount + "\n" +
                             "Toplam maç: " + t.TotalMatches + "\n" +
                             "Galibiyet: " + t.Wins + "   Mağlubiyet/Beraberlik: " + (t.TotalMatches - t.Wins) + "\n" +
                             "Galibiyet oranı: %" + t.WinRate + "\n" +
                             "Son rezervasyon: " + (t.LastReservation.HasValue ? t.LastReservation.Value.ToString("dd.MM.yyyy") : "-");
            MessageBox.Show(message, "Takım Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadTeams();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTeams();
        }

        private void btnNewTeam_Click(object sender, EventArgs e)
        {
            using (FrmAddTeam frm = new FrmAddTeam())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadTeams();
                    PageNavigator.RefreshHeader();
                }
            }
        }
    }
}
