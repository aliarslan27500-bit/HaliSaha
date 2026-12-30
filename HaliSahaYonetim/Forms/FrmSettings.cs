using System;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// AYARLAR
    /// İşletme bilgileri, çalışma saatleri, saha ücretleri ve bildirim ayarları.
    /// Değerler SQL Server'daki Ayarlar ve Sahalar tablolarına kaydedilir.
    /// </summary>
    public partial class FrmSettings : Form
    {
        public FrmSettings()
        {
            InitializeComponent();
        }

        private void FrmSettings_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvFieldPrices);
            UiHelper.AlignRight(colDayPrice, colNightPrice);
            colDayPrice.DefaultCellStyle.BackColor = UiTheme.GreenLight;
            colNightPrice.DefaultCellStyle.BackColor = UiTheme.BlueLight;

            for (int h = 0; h < 24; h++) cmbOpenTime.Items.Add(Reservation.HourText(h));
            for (int h = 1; h <= 24; h++) cmbCloseTime.Items.Add(h == 24 ? "00:00 (gece)" : Reservation.HourText(h));
            cmbSlotDuration.Items.AddRange(new object[] { "1 saat", "2 saat", "3 saat" });

            LoadSettings(DataService.GetSettings());
        }

        private void LoadSettings(BusinessSettings s)
        {
            txtBusinessName.Text = s.BusinessName;
            txtPhone.Text = s.Phone;
            txtEmail.Text = s.Email;
            txtAddress.Text = s.Address.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

            cmbOpenTime.SelectedIndex = s.OpenHour;
            cmbCloseTime.SelectedIndex = s.CloseHour - 1;
            cmbSlotDuration.SelectedIndex = Math.Max(0, Math.Min(2, s.DefaultDuration - 1));
            chkOpenWeekends.Checked = s.OpenOnWeekends;
            chkHolidayOpen.Checked = s.OpenOnHolidays;

            chkNotifyNewReservation.Checked = s.NotifyNewReservation;
            chkNotifyPayment.Checked = s.NotifyPendingPayment;
            chkNotifyMaintenance.Checked = s.NotifyMaintenance;
            chkSmsReminder.Checked = s.SmsReminder;
            numReminderMinutes.Value = s.ReminderMinutes;

            dgvFieldPrices.Rows.Clear();
            foreach (Field f in DataService.GetFields())
            {
                int i = dgvFieldPrices.Rows.Add(f.Name, f.FieldType, f.HourlyPrice.ToString("0"), f.NightPrice.ToString("0"));
                dgvFieldPrices.Rows[i].Tag = f;
            }
        }

        private void Hours_Changed(object sender, EventArgs e)
        {
            if (cmbOpenTime.SelectedIndex < 0 || cmbCloseTime.SelectedIndex < 0) return;
            int open = cmbOpenTime.SelectedIndex, close = cmbCloseTime.SelectedIndex + 1;
            lblHoursInfo.Text = close > open ? "Günde " + (close - open) + " saat açık" : "⚠ Kapanış açılıştan sonra olmalı";
            lblHoursInfo.ForeColor = close > open ? UiTheme.GreenDark : UiTheme.Red;
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            int open = cmbOpenTime.SelectedIndex, close = cmbCloseTime.SelectedIndex + 1;
            if (close <= open)
            {
                UiHelper.ShowWarning("Kapanış saati açılış saatinden sonra olmalıdır.");
                return;
            }
            if (txtBusinessName.Text.Trim().Length == 0)
            {
                UiHelper.ShowWarning("İşletme adı boş bırakılamaz.");
                return;
            }

            // Saha ücretlerini kontrol et
            foreach (DataGridViewRow row in dgvFieldPrices.Rows)
            {
                decimal day, night;
                if (!decimal.TryParse(Convert.ToString(row.Cells[colDayPrice.Index].Value), out day) ||
                    !decimal.TryParse(Convert.ToString(row.Cells[colNightPrice.Index].Value), out night) || day <= 0 || night <= 0 ||
                    day > 10000 || night > 10000)
                {
                    UiHelper.ShowWarning(row.Cells[colFieldName.Index].Value + " için geçerli bir ücret girin (1 - 10.000 ₺).");
                    return;
                }
            }

            BusinessSettings s = DataService.GetSettings();
            s.BusinessName = txtBusinessName.Text.Trim();
            s.Phone = txtPhone.Text.Trim();
            s.Email = txtEmail.Text.Trim();
            s.Address = txtAddress.Text.Trim();
            s.OpenHour = open;
            s.CloseHour = close;
            s.OpenOnWeekends = chkOpenWeekends.Checked;
            s.OpenOnHolidays = chkHolidayOpen.Checked;
            s.DefaultDuration = cmbSlotDuration.SelectedIndex + 1;
            s.NotifyNewReservation = chkNotifyNewReservation.Checked;
            s.NotifyPendingPayment = chkNotifyPayment.Checked;
            s.NotifyMaintenance = chkNotifyMaintenance.Checked;
            s.SmsReminder = chkSmsReminder.Checked;
            s.ReminderMinutes = (int)numReminderMinutes.Value;

            DataService.SaveSettings(s);

            foreach (DataGridViewRow row in dgvFieldPrices.Rows)
            {
                Field f = (Field)row.Tag;
                f.HourlyPrice = decimal.Parse(Convert.ToString(row.Cells[colDayPrice.Index].Value));
                f.NightPrice = decimal.Parse(Convert.ToString(row.Cells[colNightPrice.Index].Value));
                DataService.UpdateFieldPrices(f);
            }

            DataService.AddNotification(NotificationType.Info, "Ayarlar güncellendi.");
            PageNavigator.RefreshHeader();
            UiHelper.ShowInfo("Ayarlar kaydedildi.");
        }

        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Çalışma saatleri ve bildirim ayarları varsayılan değerlere dönsün mü?")) return;

            cmbOpenTime.SelectedIndex = 10;
            cmbCloseTime.SelectedIndex = 23;
            cmbSlotDuration.SelectedIndex = 0;
            chkOpenWeekends.Checked = true;
            chkHolidayOpen.Checked = true;
            chkNotifyNewReservation.Checked = true;
            chkNotifyPayment.Checked = true;
            chkNotifyMaintenance.Checked = true;
            chkSmsReminder.Checked = false;
            numReminderMinutes.Value = 60;
        }
    }
}
