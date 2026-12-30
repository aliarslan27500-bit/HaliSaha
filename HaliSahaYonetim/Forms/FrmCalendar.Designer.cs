namespace HaliSahaYonetim.Forms
{
    partial class FrmCalendar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlCalendarCard = new System.Windows.Forms.Panel();
            this.dgvCalendar = new System.Windows.Forms.DataGridView();
            this.colHour = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCalendarHint = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnPrevDay = new System.Windows.Forms.Button();
            this.dtpCalendarDate = new System.Windows.Forms.DateTimePicker();
            this.btnNextDay = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.lblCalendarDay = new System.Windows.Forms.Label();
            this.lblLegendAvailable = new System.Windows.Forms.Label();
            this.lblLegendBusy = new System.Windows.Forms.Label();
            this.lblLegendMaintenance = new System.Windows.Forms.Label();
            this.lblLegendPast = new System.Windows.Forms.Label();
            this.pnlCalendarCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendar)).BeginInit();
            this.pnlGap.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCalendarCard
            // 
            this.pnlCalendarCard.Controls.Add(this.dgvCalendar);
            this.pnlCalendarCard.Controls.Add(this.lblCalendarHint);
            this.pnlCalendarCard.BackColor = System.Drawing.Color.White;
            this.pnlCalendarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCalendarCard.Location = new System.Drawing.Point(0, 79);
            this.pnlCalendarCard.Name = "pnlCalendarCard";
            this.pnlCalendarCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.pnlCalendarCard.Size = new System.Drawing.Size(1000, 537);
            this.pnlCalendarCard.TabIndex = 0;
            this.pnlCalendarCard.Tag = "card";
            // 
            // dgvCalendar
            // 
            this.dgvCalendar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHour});
            this.dgvCalendar.AllowUserToAddRows = false;
            this.dgvCalendar.AllowUserToDeleteRows = false;
            this.dgvCalendar.AllowUserToResizeRows = false;
            this.dgvCalendar.BackgroundColor = System.Drawing.Color.White;
            this.dgvCalendar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCalendar.ColumnHeadersHeight = 42;
            this.dgvCalendar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCalendar.Location = new System.Drawing.Point(16, 12);
            this.dgvCalendar.MultiSelect = false;
            this.dgvCalendar.Name = "dgvCalendar";
            this.dgvCalendar.ReadOnly = true;
            this.dgvCalendar.RowHeadersVisible = false;
            this.dgvCalendar.RowTemplate.Height = 46;
            this.dgvCalendar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvCalendar.Size = new System.Drawing.Size(968, 489);
            this.dgvCalendar.TabIndex = 0;
            this.dgvCalendar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCalendar_CellDoubleClick);
            // 
            // colHour
            // 
            this.colHour.HeaderText = "SAAT";
            this.colHour.Name = "colHour";
            this.colHour.ReadOnly = true;
            this.colHour.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colHour.Width = 90;
            // 
            // lblCalendarHint
            // 
            this.lblCalendarHint.AutoSize = false;
            this.lblCalendarHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCalendarHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCalendarHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCalendarHint.Location = new System.Drawing.Point(16, 501);
            this.lblCalendarHint.Name = "lblCalendarHint";
            this.lblCalendarHint.Size = new System.Drawing.Size(968, 28);
            this.lblCalendarHint.TabIndex = 1;
            this.lblCalendarHint.Text = "ⓘ  Müsait bir hücreye çift tıklayarak o saat için hızlıca rezervasyon oluşturabilirsiniz.";
            this.lblCalendarHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Location = new System.Drawing.Point(0, 64);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.btnPrevDay);
            this.pnlToolbar.Controls.Add(this.dtpCalendarDate);
            this.pnlToolbar.Controls.Add(this.btnNextDay);
            this.pnlToolbar.Controls.Add(this.btnToday);
            this.pnlToolbar.Controls.Add(this.lblCalendarDay);
            this.pnlToolbar.Controls.Add(this.lblLegendAvailable);
            this.pnlToolbar.Controls.Add(this.lblLegendBusy);
            this.pnlToolbar.Controls.Add(this.lblLegendMaintenance);
            this.pnlToolbar.Controls.Add(this.lblLegendPast);
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1000, 64);
            this.pnlToolbar.TabIndex = 2;
            this.pnlToolbar.Tag = "card";
            // 
            // btnPrevDay
            // 
            this.btnPrevDay.BackColor = System.Drawing.Color.White;
            this.btnPrevDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevDay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnPrevDay.FlatAppearance.BorderSize = 1;
            this.btnPrevDay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnPrevDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevDay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPrevDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnPrevDay.Location = new System.Drawing.Point(20, 13);
            this.btnPrevDay.Name = "btnPrevDay";
            this.btnPrevDay.Size = new System.Drawing.Size(40, 38);
            this.btnPrevDay.TabIndex = 0;
            this.btnPrevDay.Text = "◀";
            this.btnPrevDay.UseVisualStyleBackColor = false;
            this.btnPrevDay.Click += new System.EventHandler(this.btnPrevDay_Click);
            // 
            // dtpCalendarDate
            // 
            this.dtpCalendarDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpCalendarDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCalendarDate.Location = new System.Drawing.Point(68, 19);
            this.dtpCalendarDate.Name = "dtpCalendarDate";
            this.dtpCalendarDate.Size = new System.Drawing.Size(150, 25);
            this.dtpCalendarDate.TabIndex = 1;
            this.dtpCalendarDate.ValueChanged += new System.EventHandler(this.dtpCalendarDate_ValueChanged);
            // 
            // btnNextDay
            // 
            this.btnNextDay.BackColor = System.Drawing.Color.White;
            this.btnNextDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNextDay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnNextDay.FlatAppearance.BorderSize = 1;
            this.btnNextDay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnNextDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextDay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNextDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNextDay.Location = new System.Drawing.Point(226, 13);
            this.btnNextDay.Name = "btnNextDay";
            this.btnNextDay.Size = new System.Drawing.Size(40, 38);
            this.btnNextDay.TabIndex = 2;
            this.btnNextDay.Text = "▶";
            this.btnNextDay.UseVisualStyleBackColor = false;
            this.btnNextDay.Click += new System.EventHandler(this.btnNextDay_Click);
            // 
            // btnToday
            // 
            this.btnToday.BackColor = System.Drawing.Color.White;
            this.btnToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToday.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnToday.FlatAppearance.BorderSize = 1;
            this.btnToday.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnToday.Location = new System.Drawing.Point(274, 13);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(80, 38);
            this.btnToday.TabIndex = 3;
            this.btnToday.Text = "Bugün";
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // lblCalendarDay
            // 
            this.lblCalendarDay.AutoSize = true;
            this.lblCalendarDay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCalendarDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCalendarDay.Location = new System.Drawing.Point(368, 21);
            this.lblCalendarDay.Name = "lblCalendarDay";
            this.lblCalendarDay.TabIndex = 4;
            this.lblCalendarDay.Text = "-";
            // 
            // lblLegendAvailable
            // 
            this.lblLegendAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendAvailable.AutoSize = false;
            this.lblLegendAvailable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblLegendAvailable.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLegendAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblLegendAvailable.Location = new System.Drawing.Point(606, 18);
            this.lblLegendAvailable.Name = "lblLegendAvailable";
            this.lblLegendAvailable.Size = new System.Drawing.Size(86, 28);
            this.lblLegendAvailable.TabIndex = 5;
            this.lblLegendAvailable.Tag = "badge";
            this.lblLegendAvailable.Text = "● Müsait";
            this.lblLegendAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendBusy
            // 
            this.lblLegendBusy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendBusy.AutoSize = false;
            this.lblLegendBusy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblLegendBusy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLegendBusy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblLegendBusy.Location = new System.Drawing.Point(698, 18);
            this.lblLegendBusy.Name = "lblLegendBusy";
            this.lblLegendBusy.Size = new System.Drawing.Size(86, 28);
            this.lblLegendBusy.TabIndex = 6;
            this.lblLegendBusy.Tag = "badge";
            this.lblLegendBusy.Text = "● Dolu";
            this.lblLegendBusy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendMaintenance
            // 
            this.lblLegendMaintenance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendMaintenance.AutoSize = false;
            this.lblLegendMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(249)))), ((int)(((byte)(195)))));
            this.lblLegendMaintenance.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLegendMaintenance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblLegendMaintenance.Location = new System.Drawing.Point(790, 18);
            this.lblLegendMaintenance.Name = "lblLegendMaintenance";
            this.lblLegendMaintenance.Size = new System.Drawing.Size(96, 28);
            this.lblLegendMaintenance.TabIndex = 7;
            this.lblLegendMaintenance.Tag = "badge";
            this.lblLegendMaintenance.Text = "● Bakımda";
            this.lblLegendMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendPast
            // 
            this.lblLegendPast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendPast.AutoSize = false;
            this.lblLegendPast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lblLegendPast.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLegendPast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLegendPast.Location = new System.Drawing.Point(892, 18);
            this.lblLegendPast.Name = "lblLegendPast";
            this.lblLegendPast.Size = new System.Drawing.Size(88, 28);
            this.lblLegendPast.TabIndex = 8;
            this.lblLegendPast.Tag = "badge";
            this.lblLegendPast.Text = "● Geçmiş";
            this.lblLegendPast.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmCalendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.pnlCalendarCard);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCalendar";
            this.ShowInTaskbar = false;
            this.Text = "Rezervasyon Takvimi";
            this.Load += new System.EventHandler(this.FrmCalendar_Load);
            this.pnlCalendarCard.ResumeLayout(false);
            this.pnlCalendarCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendar)).EndInit();
            this.pnlGap.ResumeLayout(false);
            this.pnlGap.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlCalendarCard;
        private System.Windows.Forms.DataGridView dgvCalendar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHour;
        private System.Windows.Forms.Label lblCalendarHint;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnPrevDay;
        private System.Windows.Forms.DateTimePicker dtpCalendarDate;
        private System.Windows.Forms.Button btnNextDay;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Label lblCalendarDay;
        private System.Windows.Forms.Label lblLegendAvailable;
        private System.Windows.Forms.Label lblLegendBusy;
        private System.Windows.Forms.Label lblLegendMaintenance;
        private System.Windows.Forms.Label lblLegendPast;
    }
}
