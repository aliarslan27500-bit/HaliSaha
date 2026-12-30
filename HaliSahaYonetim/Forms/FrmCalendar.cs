using System;
using System.Drawing;
using System.Windows.Forms;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// REZERVASYON TAKVİMİ
    /// Satırlar saatler, sütunlar sahalardır. Her hücre o saatteki durumu gösterir:
    ///   Yeşil = Müsait, Kırmızı = Dolu, Sarı = Bakımda, Gri = Geçmiş saat
    /// Müsait hücreye çift tıklanınca o saat için yeni rezervasyon formu açılır.
    /// Saha sütunları veriye göre kod ile eklenir (saha sayısı değişebileceği için).
    /// </summary>
    public partial class FrmCalendar : Form
    {
        private BusinessSettings settings;

        public FrmCalendar()
        {
            InitializeComponent();
        }

        private void FrmCalendar_Load(object sender, EventArgs e)
        {
            settings = DataService.GetSettings();
            SetupGrid();
            dtpCalendarDate.Value = DateTime.Today;   // ValueChanged -> LoadCalendar
            LoadCalendar();
        }

        private void SetupGrid()
        {
            dgvCalendar.EnableHeadersVisualStyles = false;
            dgvCalendar.GridColor = Color.White;
            dgvCalendar.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvCalendar.ColumnHeadersHeight = 54;
            dgvCalendar.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.Navy;
            dgvCalendar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCalendar.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.Navy;
            dgvCalendar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCalendar.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCalendar.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvCalendar.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCalendar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCalendar.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            colHour.DefaultCellStyle.BackColor = UiTheme.TableHeader;
            colHour.DefaultCellStyle.SelectionBackColor = UiTheme.TableHeader;
            colHour.DefaultCellStyle.ForeColor = UiTheme.DarkGray;
            colHour.DefaultCellStyle.SelectionForeColor = UiTheme.DarkGray;
            colHour.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            colHour.Frozen = true;

            // Her saha için bir sütun ekle
            foreach (Field f in DataService.GetFields())
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn
                {
                    Name = "colField" + f.Id,
                    HeaderText = f.Name.ToUpper() + "\n" + f.FieldType + "  •  " + UiHelper.Money(f.HourlyPrice),
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    MinimumWidth = 140,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Tag = f
                };
                dgvCalendar.Columns.Add(col);
            }
        }

        private void LoadCalendar()
        {
            DateTime date = dtpCalendarDate.Value.Date;
            lblCalendarDay.Text = date.ToString("dd MMMM yyyy, dddd");

            dgvCalendar.Rows.Clear();
            for (int hour = settings.OpenHour; hour < settings.CloseHour; hour++)
            {
                int rowIndex = dgvCalendar.Rows.Add();
                DataGridViewRow row = dgvCalendar.Rows[rowIndex];
                row.Cells[0].Value = Reservation.HourText(hour);
                row.Tag = hour;

                for (int c = 1; c < dgvCalendar.Columns.Count; c++)
                {
                    Field field = (Field)dgvCalendar.Columns[c].Tag;
                    FillCell(row.Cells[c], field, date, hour);
                }
            }
            dgvCalendar.ClearSelection();
        }

        /// <summary>Tek bir hücrenin yazısını ve rengini belirler.</summary>
        private void FillCell(DataGridViewCell cell, Field field, DateTime date, int hour)
        {
            Reservation r = DataService.GetReservationAt(field.Id, date, hour);
            bool isPast = date.AddHours(hour + 1) <= DateTime.Now;
            string status;

            if (r != null)
            {
                status = FieldStatus.Dolu;
                cell.Value = r.CustomerName + "\n" + (r.TeamName == "-" ? r.TimeText : r.TeamName);
                cell.ToolTipText = r.TimeText + "  •  " + r.CustomerName + "  •  " + r.Phone + "\nÖdeme: " + r.PaymentStatus;
            }
            else if (field.IsUnderMaintenance && date >= DateTime.Today)
            {
                status = FieldStatus.Bakimda;
                cell.Value = "Bakımda";
            }
            else if (isPast)
            {
                status = "Geçmiş";
                cell.Value = "—";
            }
            else if (DataService.GetClosedReason(date) != null)
            {
                status = "Geçmiş";
                cell.Value = "Kapalı";
                cell.ToolTipText = DataService.GetClosedReason(date);
            }
            else
            {
                status = FieldStatus.Musait;
                cell.Value = "Müsait";
                cell.ToolTipText = "Çift tıklayarak rezervasyon oluşturun";
            }

            cell.Tag = r;
            Color fore, back;
            UiHelper.GetStatusColors(status, out fore, out back);
            cell.Style.BackColor = back;
            cell.Style.ForeColor = fore;
            cell.Style.SelectionBackColor = ControlPaint.Dark(back, 0.05f);
            cell.Style.SelectionForeColor = fore;
        }

        private void dgvCalendar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;

            DataGridViewCell cell = dgvCalendar.Rows[e.RowIndex].Cells[e.ColumnIndex];
            Field field = (Field)dgvCalendar.Columns[e.ColumnIndex].Tag;
            int hour = (int)dgvCalendar.Rows[e.RowIndex].Tag;
            Reservation r = cell.Tag as Reservation;

            if (r != null)
            {
                using (FrmAddReservation frm = new FrmAddReservation(r, true)) frm.ShowDialog(this);
                return;
            }

            if (Convert.ToString(cell.Value) != "Müsait") return;

            using (FrmAddReservation frm = new FrmAddReservation(field.Id, dtpCalendarDate.Value.Date, hour))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadCalendar();
                    PageNavigator.RefreshHeader();
                }
            }
        }

        #region Gün değiştirme

        private void dtpCalendarDate_ValueChanged(object sender, EventArgs e)
        {
            if (settings != null) LoadCalendar();
        }

        private void btnPrevDay_Click(object sender, EventArgs e)
        {
            dtpCalendarDate.Value = dtpCalendarDate.Value.AddDays(-1);
        }

        private void btnNextDay_Click(object sender, EventArgs e)
        {
            dtpCalendarDate.Value = dtpCalendarDate.Value.AddDays(1);
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpCalendarDate.Value = DateTime.Today;
        }

        #endregion
    }
}
