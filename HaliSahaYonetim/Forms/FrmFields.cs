using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HaliSahaYonetim.Controls;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// SAHALAR SAYFASI
    /// Her saha bir FieldCard (Controls klasörü) olarak gösterilir.
    /// Müsait sahada "Rezervasyon Yap", dolu / bakımdaki sahada "Detay" butonu çıkar.
    /// </summary>
    public partial class FrmFields : Form
    {
        public FrmFields()
        {
            InitializeComponent();
        }

        private void FrmFields_Load(object sender, EventArgs e)
        {
            LoadFields();
        }

        private void LoadFields()
        {
            List<Field> fields = DataService.GetFields();

            flpFields.SuspendLayout();
            flpFields.Controls.Clear();
            foreach (Field f in fields)
            {
                FieldCard card = new FieldCard(f);
                card.ActionClicked += FieldCard_ActionClicked;
                flpFields.Controls.Add(card);
            }
            flpFields.ResumeLayout();

            int available = fields.Count(f => DataService.GetFieldStatusNow(f) == FieldStatus.Musait);
            int busy = fields.Count(f => DataService.GetFieldStatusNow(f) == FieldStatus.Dolu);
            int maintenance = fields.Count(f => f.IsUnderMaintenance);
            lblFieldsSummary.Text = fields.Count + " saha  •  " + available + " müsait  •  " + busy + " dolu  •  " + maintenance + " bakımda";
        }

        private void FieldCard_ActionClicked(object sender, EventArgs e)
        {
            FieldCard card = (FieldCard)sender;

            if (card.Status == FieldStatus.Musait)
            {
                int nextHour = Math.Min(DateTime.Now.Hour + 1, DataService.GetSettings().CloseHour - 1);
                using (FrmAddReservation frm = new FrmAddReservation(card.Field.Id, DateTime.Today, nextHour))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadFields();
                        PageNavigator.RefreshHeader();
                    }
                }
                return;
            }

            ShowFieldDetail(card.Field, card.Status);
        }

        /// <summary>Saha detayı ve bugünkü rezervasyonları (şimdilik mesaj kutusunda).</summary>
        private void ShowFieldDetail(Field field, string status)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(field.Name + "  (" + field.FieldType + ")");
            sb.AppendLine("Durum: " + status);
            sb.AppendLine("Saatlik ücret: " + UiHelper.Money(field.HourlyPrice));
            sb.AppendLine(field.Description);
            sb.AppendLine();
            sb.AppendLine("Bugünkü rezervasyonlar:");

            List<Reservation> today = DataService.GetReservations(DateTime.Today, field.Id, null, null, null)
                                                 .Where(r => !r.IsCancelled).OrderBy(r => r.StartHour).ToList();
            if (today.Count == 0) sb.AppendLine("  - Yok");
            foreach (Reservation r in today)
                sb.AppendLine("  • " + r.TimeText + "   " + r.CustomerName + "  (" + r.TeamName + ")");

            MessageBox.Show(sb.ToString(), field.Name + " Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddField_Click(object sender, EventArgs e)
        {
            using (FrmAddField frm = new FrmAddField())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadFields();
                    PageNavigator.RefreshHeader();
                }
            }
        }
    }
}
