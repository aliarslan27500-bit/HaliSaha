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
    /// YENİ REZERVASYON / DÜZENLE / GÖRÜNTÜLE (Diyalog penceresi)
    ///
    /// Aynı form üç şekilde kullanılır:
    ///   new FrmAddReservation()                       -> Yeni rezervasyon
    ///   new FrmAddReservation(saha, tarih, saat)      -> Takvimden hızlı rezervasyon
    ///   new FrmAddReservation(rezervasyon, false)     -> Düzenleme
    ///   new FrmAddReservation(rezervasyon, true)      -> Sadece görüntüleme
    /// Kaydet'e basılınca DialogResult = OK döner; çağıran sayfa listesini yeniler.
    /// </summary>
    public partial class FrmAddReservation : Form
    {
        private readonly Reservation editing;      // Düzenlenen / görüntülenen kayıt (yeni ise null)
        private readonly bool readOnly;
        private readonly int? presetFieldId;
        private readonly DateTime? presetDate;
        private readonly int? presetHour;

        private BusinessSettings settings;
        private bool isLoading;
        private int openHour, closeHour;           // Saat listesinin sınırları
        private decimal autoFee;                   // Saha ve saate göre otomatik gelen ücret

        public FrmAddReservation()
        {
            InitializeComponent();
        }

        /// <summary>Takvimden / saha kartından açılış: saha, tarih ve saat hazır gelir.</summary>
        public FrmAddReservation(int fieldId, DateTime date, int? hour) : this()
        {
            presetFieldId = fieldId;
            presetDate = date;
            presetHour = hour;
        }

        /// <summary>Düzenleme veya görüntüleme.</summary>
        public FrmAddReservation(Reservation reservation, bool readOnly) : this()
        {
            editing = reservation;
            this.readOnly = readOnly;
        }

        private void FrmAddReservation_Load(object sender, EventArgs e)
        {
            isLoading = true;
            settings = DataService.GetSettings();

            // Çalışma saatleri sonradan daraltılmış olsa bile eski kaydın saati doğru görünsün
            openHour = editing != null ? Math.Min(settings.OpenHour, editing.StartHour) : settings.OpenHour;
            closeHour = editing != null ? Math.Max(settings.CloseHour, editing.EndHour) : settings.CloseHour;

            UiHelper.ApplyRoundedCorners(this);

            FillCombos();

            if (editing != null) LoadReservation(editing);
            else LoadDefaults();

            isLoading = false;
            UpdateSummary();

            if (editing != null && readOnly) SetReadOnlyMode();
            else if (editing != null)
            {
                lblHeaderTitle.Text = "Rezervasyonu Düzenle  #" + editing.Id;
                lblHeaderIcon.Text = "✏";
                btnSave.Text = "✔  Değişiklikleri Kaydet";
                Text = "Rezervasyonu Düzenle";
            }
        }

        #region Başlangıç değerleri

        private void FillCombos()
        {
            foreach (Customer c in DataService.GetCustomers(null)) cmbCustomer.Items.Add(c);

            cmbTeam.Items.Add("-");
            foreach (Team t in DataService.GetTeams(null)) cmbTeam.Items.Add(t.Name);

            foreach (Field f in DataService.GetFields()) cmbField.Items.Add(f);

            cmbPaymentStatus.Items.AddRange(PaymentStatus.All);
            cmbStatus.Items.AddRange(ReservationStatus.All);

            for (int h = openHour; h < closeHour; h++)
                cmbStartTime.Items.Add(Reservation.HourText(h));

            dtpDate.MinDate = DateTime.Today.AddYears(-1);
        }

        private void LoadDefaults()
        {
            Field field = presetFieldId.HasValue
                ? DataService.GetField(presetFieldId.Value)
                : DataService.GetFields().FirstOrDefault(f => !f.IsUnderMaintenance);

            cmbField.SelectedItem = field;

            dtpDate.Value = presetDate ?? DateTime.Today;

            int hour = presetHour ?? Math.Max(settings.OpenHour, Math.Min(DateTime.Now.Hour + 1, settings.CloseHour - 1));
            SelectStartHour(hour);
            cmbEndTime.SelectedIndex = Math.Max(0, Math.Min(settings.DefaultDuration, cmbEndTime.Items.Count) - 1);
            ApplyAutoFee();
            cmbPaymentStatus.SelectedItem = PaymentStatus.Odenmedi;
            cmbStatus.SelectedItem = ReservationStatus.Onaylandi;
        }

        private void LoadReservation(Reservation r)
        {
            cmbCustomer.Text = r.CustomerName;
            mtbPhone.Text = r.Phone;
            cmbTeam.Text = r.TeamName;
            cmbField.SelectedItem = DataService.GetField(r.FieldId);
            dtpDate.Value = r.Date;
            SelectStartHour(r.StartHour);
            cmbEndTime.SelectedIndex = Math.Max(0, r.EndHour - r.StartHour - 1);
            numHourlyFee.Value = r.HourlyPrice;
            if (SelectedField != null) autoFee = SelectedField.PriceAt(r.StartHour);
            cmbPaymentStatus.SelectedItem = r.PaymentStatus;
            cmbStatus.SelectedItem = r.Status;
            txtNote.Text = r.Note;
        }

        private void SetReadOnlyMode()
        {
            Text = "Rezervasyon Detayı";
            lblHeaderTitle.Text = "Rezervasyon Detayı  #" + editing.Id;
            lblHeaderSubtitle.Text = "Durum: " + editing.Status + "   •   Ödeme: " + editing.PaymentStatus;
            lblHeaderIcon.Text = "👁";

            foreach (Control c in pnlFormCard.Controls)
                if (!(c is Label)) c.Enabled = false;

            btnSave.Visible = false;
            btnCancel.Text = "Kapat";
            lblFooterHint.Text = "Görüntüleme modu – değişiklik yapılamaz.";
        }

        private void SelectStartHour(int hour)
        {
            int index = hour - openHour;
            if (index >= 0 && index < cmbStartTime.Items.Count) cmbStartTime.SelectedIndex = index;
            else cmbStartTime.SelectedIndex = 0;
        }

        #endregion

        #region Seçim değişiklikleri

        private int StartHour
        {
            get { return openHour + Math.Max(0, cmbStartTime.SelectedIndex); }
        }

        private int EndHour
        {
            get { return StartHour + 1 + Math.Max(0, cmbEndTime.SelectedIndex); }
        }

        private Field SelectedField
        {
            get { return cmbField.SelectedItem as Field; }
        }

        /// <summary>Başlangıç saati değişince bitiş saati listesi yeniden oluşturulur.</summary>
        private void cmbStartTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            int oldDuration = Math.Max(0, cmbEndTime.SelectedIndex);
            cmbEndTime.Items.Clear();
            for (int h = StartHour + 1; h <= closeHour; h++)
                cmbEndTime.Items.Add(Reservation.HourText(h) + "  (" + (h - StartHour) + " saat)");

            cmbEndTime.SelectedIndex = Math.Min(oldDuration, cmbEndTime.Items.Count - 1);

            // Gündüz / akşam ücreti değişsin (elle ücret yazıldıysa dokunma)
            if (!isLoading && numHourlyFee.Value == autoFee) ApplyAutoFee();
            UpdateSummary();
        }

        private void cmbField_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading) ApplyAutoFee();
            UpdateSummary();
        }

        /// <summary>Seçili saha ve başlangıç saatine göre ücreti yazar (18:00 ve sonrası akşam ücreti).</summary>
        private void ApplyAutoFee()
        {
            if (SelectedField == null) return;
            autoFee = SelectedField.PriceAt(StartHour);
            numHourlyFee.Value = autoFee;
        }

        /// <summary>Kayıtlı müşteri seçilince telefon ve takım otomatik dolar.</summary>
        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            Customer c = cmbCustomer.SelectedItem as Customer;
            if (c == null) return;
            mtbPhone.Text = c.Phone;
            cmbTeam.Text = c.TeamName;
        }

        private void Summary_Changed(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        /// <summary>Sağdaki "Rezervasyon Özeti" kartını günceller.</summary>
        private void UpdateSummary()
        {
            if (isLoading || cmbStartTime.SelectedIndex < 0 || cmbEndTime.SelectedIndex < 0) return;

            Field field = SelectedField;
            int duration = EndHour - StartHour;
            decimal total = numHourlyFee.Value * duration;

            txtTotalFee.Text = UiHelper.Money(total);
            lblSumField.Text = field != null ? field.Name.ToUpper() : "-";
            lblSumFieldType.Text = field != null ? field.FieldType + "  •  " + (field.IsIndoor ? "Kapalı" : "Açık") : "";
            lblSumDate.Text = "▦  " + dtpDate.Value.ToString("dd MMMM yyyy, dddd");
            lblSumTime.Text = Reservation.HourText(StartHour) + " - " + Reservation.HourText(EndHour);
            lblSumDuration.Text = duration + " Saat  •  " + UiHelper.Money(numHourlyFee.Value) + " / saat" +
                                  (StartHour >= Field.NightStartHour ? "  (akşam)" : "");
            lblSumFee.Text = UiHelper.Money(total);

            string payment = cmbPaymentStatus.SelectedItem as string ?? PaymentStatus.Odenmedi;
            UiHelper.StyleBadge(lblSumPayment, payment);

            // Müsaitlik kontrolü
            if (field == null) return;
            if (field.IsUnderMaintenance)
                SetAvailability("⚠  " + field.Name + " bakımda, rezervasyon alınamaz.", UiTheme.Yellow);
            else if (DataService.GetClosedReason(dtpDate.Value) != null)
                SetAvailability("⚠  " + DataService.GetClosedReason(dtpDate.Value), UiTheme.Yellow);
            else if (DataService.IsSlotAvailable(field.Id, dtpDate.Value, StartHour, EndHour, editing != null ? editing.Id : 0))
                SetAvailability("✔  Seçilen saat aralığı müsait.", Color.FromArgb(74, 222, 128));
            else
                SetAvailability("✖  Bu saat aralığında başka bir rezervasyon var!", Color.FromArgb(252, 165, 165));
        }

        private void SetAvailability(string text, Color color)
        {
            lblSumAvailability.Text = text;
            lblSumAvailability.ForeColor = color;
        }

        #endregion

        #region Kaydet / İptal

        private void btnSave_Click(object sender, EventArgs e)
        {
            Field field = SelectedField;

            if (cmbCustomer.Text.Trim().Length < 3)
            {
                UiHelper.ShowWarning("Lütfen müşteri adını girin.");
                cmbCustomer.Focus();
                return;
            }
            if (!mtbPhone.MaskCompleted)
            {
                UiHelper.ShowWarning("Lütfen telefon numarasını eksiksiz girin.");
                mtbPhone.Focus();
                return;
            }
            if (field == null)
            {
                UiHelper.ShowWarning("Lütfen saha seçin.");
                return;
            }
            if (field.IsUnderMaintenance)
            {
                UiHelper.ShowWarning(field.Name + " bakımda olduğu için rezervasyon yapılamaz.");
                return;
            }
            if (editing == null && dtpDate.Value.Date.AddHours(StartHour) < DateTime.Now.AddHours(-1))
            {
                UiHelper.ShowWarning("Geçmiş bir tarih / saat için rezervasyon oluşturulamaz.");
                return;
            }
            string closed = DataService.GetClosedReason(dtpDate.Value);
            if (closed != null && (editing == null || editing.Date != dtpDate.Value.Date))
            {
                UiHelper.ShowWarning(closed + " Lütfen başka bir gün seçin.");
                return;
            }
            bool cancelling = (cmbStatus.SelectedItem as string) == ReservationStatus.Iptal;
            if (!cancelling && !DataService.IsSlotAvailable(field.Id, dtpDate.Value, StartHour, EndHour, editing != null ? editing.Id : 0))
            {
                UiHelper.ShowWarning("Seçilen saat aralığında " + field.Name + " dolu. Lütfen başka bir saat seçin.");
                return;
            }

            Reservation r = new Reservation
            {
                Id = editing != null ? editing.Id : 0,
                Date = dtpDate.Value.Date,
                StartHour = StartHour,
                EndHour = EndHour,
                FieldId = field.Id,
                FieldName = field.Name,
                CustomerName = cmbCustomer.Text.Trim(),
                TeamName = string.IsNullOrWhiteSpace(cmbTeam.Text) ? "-" : cmbTeam.Text.Trim(),
                Phone = mtbPhone.Text,
                HourlyPrice = numHourlyFee.Value,
                PaymentStatus = cmbPaymentStatus.SelectedItem as string ?? PaymentStatus.Odenmedi,
                Status = cmbStatus.SelectedItem as string ?? ReservationStatus.Onaylandi,
                Note = txtNote.Text.Trim()
            };

            if (editing == null) DataService.AddReservation(r);
            else DataService.UpdateReservation(r);

            UiHelper.ShowInfo(editing == null ? "Rezervasyon başarıyla oluşturuldu." : "Rezervasyon güncellendi.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #endregion
    }
}
