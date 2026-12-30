namespace HaliSahaYonetim.Forms
{
    partial class FrmSettings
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
            this.tlpSettings = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBusinessCard = new System.Windows.Forms.Panel();
            this.lblBusinessTitle = new System.Windows.Forms.Label();
            this.lblBusinessName = new System.Windows.Forms.Label();
            this.txtBusinessName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pnlHoursCard = new System.Windows.Forms.Panel();
            this.lblHoursTitle = new System.Windows.Forms.Label();
            this.lblOpenTime = new System.Windows.Forms.Label();
            this.cmbOpenTime = new System.Windows.Forms.ComboBox();
            this.lblCloseTime = new System.Windows.Forms.Label();
            this.cmbCloseTime = new System.Windows.Forms.ComboBox();
            this.chkOpenWeekends = new System.Windows.Forms.CheckBox();
            this.chkHolidayOpen = new System.Windows.Forms.CheckBox();
            this.lblSlotDuration = new System.Windows.Forms.Label();
            this.cmbSlotDuration = new System.Windows.Forms.ComboBox();
            this.lblHoursInfo = new System.Windows.Forms.Label();
            this.pnlPricesCard = new System.Windows.Forms.Panel();
            this.lblPricesTitle = new System.Windows.Forms.Label();
            this.dgvFieldPrices = new System.Windows.Forms.DataGridView();
            this.colFieldName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFieldType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDayPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNightPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlNotifyCard = new System.Windows.Forms.Panel();
            this.lblNotifyTitle = new System.Windows.Forms.Label();
            this.chkNotifyNewReservation = new System.Windows.Forms.CheckBox();
            this.chkNotifyPayment = new System.Windows.Forms.CheckBox();
            this.chkNotifyMaintenance = new System.Windows.Forms.CheckBox();
            this.chkSmsReminder = new System.Windows.Forms.CheckBox();
            this.lblReminder = new System.Windows.Forms.Label();
            this.numReminderMinutes = new System.Windows.Forms.NumericUpDown();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblSettingsInfo = new System.Windows.Forms.Label();
            this.btnResetSettings = new System.Windows.Forms.Button();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.tlpSettings.SuspendLayout();
            this.pnlBusinessCard.SuspendLayout();
            this.pnlHoursCard.SuspendLayout();
            this.pnlPricesCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFieldPrices)).BeginInit();
            this.pnlNotifyCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReminderMinutes)).BeginInit();
            this.pnlGap.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpSettings
            // 
            this.tlpSettings.ColumnCount = 2;
            this.tlpSettings.RowCount = 2;
            this.tlpSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSettings.Controls.Add(this.pnlBusinessCard, 0, 0);
            this.tlpSettings.Controls.Add(this.pnlHoursCard, 1, 0);
            this.tlpSettings.Controls.Add(this.pnlPricesCard, 0, 1);
            this.tlpSettings.Controls.Add(this.pnlNotifyCard, 1, 1);
            this.tlpSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSettings.Location = new System.Drawing.Point(0, 0);
            this.tlpSettings.Name = "tlpSettings";
            this.tlpSettings.Size = new System.Drawing.Size(1000, 537);
            this.tlpSettings.TabIndex = 0;
            // 
            // pnlBusinessCard
            // 
            this.pnlBusinessCard.Controls.Add(this.lblBusinessTitle);
            this.pnlBusinessCard.Controls.Add(this.lblBusinessName);
            this.pnlBusinessCard.Controls.Add(this.txtBusinessName);
            this.pnlBusinessCard.Controls.Add(this.lblPhone);
            this.pnlBusinessCard.Controls.Add(this.txtPhone);
            this.pnlBusinessCard.Controls.Add(this.lblEmail);
            this.pnlBusinessCard.Controls.Add(this.txtEmail);
            this.pnlBusinessCard.Controls.Add(this.lblAddress);
            this.pnlBusinessCard.Controls.Add(this.txtAddress);
            this.pnlBusinessCard.BackColor = System.Drawing.Color.White;
            this.pnlBusinessCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBusinessCard.Location = new System.Drawing.Point(0, 0);
            this.pnlBusinessCard.Margin = new System.Windows.Forms.Padding(0, 0, 15, 15);
            this.pnlBusinessCard.Name = "pnlBusinessCard";
            this.pnlBusinessCard.Size = new System.Drawing.Size(485, 260);
            this.pnlBusinessCard.TabIndex = 0;
            this.pnlBusinessCard.Tag = "card";
            // 
            // lblBusinessTitle
            // 
            this.lblBusinessTitle.AutoSize = true;
            this.lblBusinessTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusinessTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblBusinessTitle.Location = new System.Drawing.Point(18, 14);
            this.lblBusinessTitle.Name = "lblBusinessTitle";
            this.lblBusinessTitle.TabIndex = 0;
            this.lblBusinessTitle.Text = "▣  İşletme Bilgileri";
            // 
            // lblBusinessName
            // 
            this.lblBusinessName.AutoSize = true;
            this.lblBusinessName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusinessName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblBusinessName.Location = new System.Drawing.Point(18, 50);
            this.lblBusinessName.Name = "lblBusinessName";
            this.lblBusinessName.TabIndex = 1;
            this.lblBusinessName.Text = "İşletme Adı";
            // 
            // txtBusinessName
            // 
            this.txtBusinessName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBusinessName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBusinessName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBusinessName.Location = new System.Drawing.Point(18, 72);
            this.txtBusinessName.Name = "txtBusinessName";
            this.txtBusinessName.Size = new System.Drawing.Size(448, 26);
            this.txtBusinessName.TabIndex = 2;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblPhone.Location = new System.Drawing.Point(18, 108);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Telefon";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPhone.Location = new System.Drawing.Point(18, 130);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(210, 26);
            this.txtPhone.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEmail.Location = new System.Drawing.Point(240, 108);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "E-posta";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.Location = new System.Drawing.Point(240, 130);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(226, 26);
            this.txtEmail.TabIndex = 6;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblAddress.Location = new System.Drawing.Point(18, 166);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Text = "Adres";
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAddress.Location = new System.Drawing.Point(18, 188);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(448, 56);
            this.txtAddress.TabIndex = 8;
            // 
            // pnlHoursCard
            // 
            this.pnlHoursCard.Controls.Add(this.lblHoursTitle);
            this.pnlHoursCard.Controls.Add(this.lblOpenTime);
            this.pnlHoursCard.Controls.Add(this.cmbOpenTime);
            this.pnlHoursCard.Controls.Add(this.lblCloseTime);
            this.pnlHoursCard.Controls.Add(this.cmbCloseTime);
            this.pnlHoursCard.Controls.Add(this.chkOpenWeekends);
            this.pnlHoursCard.Controls.Add(this.chkHolidayOpen);
            this.pnlHoursCard.Controls.Add(this.lblSlotDuration);
            this.pnlHoursCard.Controls.Add(this.cmbSlotDuration);
            this.pnlHoursCard.Controls.Add(this.lblHoursInfo);
            this.pnlHoursCard.BackColor = System.Drawing.Color.White;
            this.pnlHoursCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoursCard.Location = new System.Drawing.Point(0, 0);
            this.pnlHoursCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.pnlHoursCard.Name = "pnlHoursCard";
            this.pnlHoursCard.Size = new System.Drawing.Size(485, 260);
            this.pnlHoursCard.TabIndex = 1;
            this.pnlHoursCard.Tag = "card";
            // 
            // lblHoursTitle
            // 
            this.lblHoursTitle.AutoSize = true;
            this.lblHoursTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHoursTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblHoursTitle.Location = new System.Drawing.Point(18, 14);
            this.lblHoursTitle.Name = "lblHoursTitle";
            this.lblHoursTitle.TabIndex = 0;
            this.lblHoursTitle.Text = "◷  Çalışma Saatleri";
            // 
            // lblOpenTime
            // 
            this.lblOpenTime.AutoSize = true;
            this.lblOpenTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOpenTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblOpenTime.Location = new System.Drawing.Point(18, 50);
            this.lblOpenTime.Name = "lblOpenTime";
            this.lblOpenTime.TabIndex = 1;
            this.lblOpenTime.Text = "Açılış Saati";
            // 
            // cmbOpenTime
            // 
            this.cmbOpenTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOpenTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbOpenTime.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbOpenTime.FormattingEnabled = true;
            this.cmbOpenTime.Location = new System.Drawing.Point(18, 72);
            this.cmbOpenTime.Name = "cmbOpenTime";
            this.cmbOpenTime.Size = new System.Drawing.Size(140, 28);
            this.cmbOpenTime.TabIndex = 2;
            this.cmbOpenTime.SelectedIndexChanged += new System.EventHandler(this.Hours_Changed);
            // 
            // lblCloseTime
            // 
            this.lblCloseTime.AutoSize = true;
            this.lblCloseTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCloseTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblCloseTime.Location = new System.Drawing.Point(175, 50);
            this.lblCloseTime.Name = "lblCloseTime";
            this.lblCloseTime.TabIndex = 3;
            this.lblCloseTime.Text = "Kapanış Saati";
            // 
            // cmbCloseTime
            // 
            this.cmbCloseTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCloseTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCloseTime.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCloseTime.FormattingEnabled = true;
            this.cmbCloseTime.Location = new System.Drawing.Point(175, 72);
            this.cmbCloseTime.Name = "cmbCloseTime";
            this.cmbCloseTime.Size = new System.Drawing.Size(140, 28);
            this.cmbCloseTime.TabIndex = 4;
            this.cmbCloseTime.SelectedIndexChanged += new System.EventHandler(this.Hours_Changed);
            // 
            // chkOpenWeekends
            // 
            this.chkOpenWeekends.AutoSize = true;
            this.chkOpenWeekends.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOpenWeekends.Checked = true;
            this.chkOpenWeekends.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOpenWeekends.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkOpenWeekends.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkOpenWeekends.Location = new System.Drawing.Point(18, 116);
            this.chkOpenWeekends.Name = "chkOpenWeekends";
            this.chkOpenWeekends.TabIndex = 5;
            this.chkOpenWeekends.Text = "Hafta sonu açık";
            this.chkOpenWeekends.UseVisualStyleBackColor = true;
            // 
            // chkHolidayOpen
            // 
            this.chkHolidayOpen.AutoSize = true;
            this.chkHolidayOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHolidayOpen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkHolidayOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkHolidayOpen.Location = new System.Drawing.Point(18, 142);
            this.chkHolidayOpen.Name = "chkHolidayOpen";
            this.chkHolidayOpen.TabIndex = 6;
            this.chkHolidayOpen.Text = "Resmi tatillerde açık";
            this.chkHolidayOpen.UseVisualStyleBackColor = true;
            // 
            // lblSlotDuration
            // 
            this.lblSlotDuration.AutoSize = true;
            this.lblSlotDuration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSlotDuration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblSlotDuration.Location = new System.Drawing.Point(18, 176);
            this.lblSlotDuration.Name = "lblSlotDuration";
            this.lblSlotDuration.TabIndex = 7;
            this.lblSlotDuration.Text = "Rezervasyon Süresi";
            // 
            // cmbSlotDuration
            // 
            this.cmbSlotDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlotDuration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSlotDuration.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSlotDuration.FormattingEnabled = true;
            this.cmbSlotDuration.Location = new System.Drawing.Point(18, 198);
            this.cmbSlotDuration.Name = "cmbSlotDuration";
            this.cmbSlotDuration.Size = new System.Drawing.Size(140, 28);
            this.cmbSlotDuration.TabIndex = 8;
            // 
            // lblHoursInfo
            // 
            this.lblHoursInfo.AutoSize = true;
            this.lblHoursInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHoursInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblHoursInfo.Location = new System.Drawing.Point(175, 202);
            this.lblHoursInfo.Name = "lblHoursInfo";
            this.lblHoursInfo.TabIndex = 9;
            this.lblHoursInfo.Text = "-";
            // 
            // pnlPricesCard
            // 
            this.pnlPricesCard.Controls.Add(this.lblPricesTitle);
            this.pnlPricesCard.Controls.Add(this.dgvFieldPrices);
            this.pnlPricesCard.BackColor = System.Drawing.Color.White;
            this.pnlPricesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPricesCard.Location = new System.Drawing.Point(0, 0);
            this.pnlPricesCard.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlPricesCard.Name = "pnlPricesCard";
            this.pnlPricesCard.Size = new System.Drawing.Size(485, 260);
            this.pnlPricesCard.TabIndex = 2;
            this.pnlPricesCard.Tag = "card";
            // 
            // lblPricesTitle
            // 
            this.lblPricesTitle.AutoSize = true;
            this.lblPricesTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPricesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPricesTitle.Location = new System.Drawing.Point(18, 14);
            this.lblPricesTitle.Name = "lblPricesTitle";
            this.lblPricesTitle.TabIndex = 0;
            this.lblPricesTitle.Text = "₺  Saha Ücretleri";
            // 
            // dgvFieldPrices
            // 
            this.dgvFieldPrices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFieldName,
            this.colFieldType,
            this.colDayPrice,
            this.colNightPrice});
            this.dgvFieldPrices.AllowUserToAddRows = false;
            this.dgvFieldPrices.AllowUserToDeleteRows = false;
            this.dgvFieldPrices.AllowUserToResizeRows = false;
            this.dgvFieldPrices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFieldPrices.BackgroundColor = System.Drawing.Color.White;
            this.dgvFieldPrices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFieldPrices.ColumnHeadersHeight = 42;
            this.dgvFieldPrices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFieldPrices.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvFieldPrices.Location = new System.Drawing.Point(18, 48);
            this.dgvFieldPrices.MultiSelect = false;
            this.dgvFieldPrices.Name = "dgvFieldPrices";
            this.dgvFieldPrices.RowHeadersVisible = false;
            this.dgvFieldPrices.RowTemplate.Height = 38;
            this.dgvFieldPrices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFieldPrices.Size = new System.Drawing.Size(448, 196);
            this.dgvFieldPrices.TabIndex = 1;
            // 
            // colFieldName
            // 
            this.colFieldName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFieldName.FillWeight = 90F;
            this.colFieldName.HeaderText = "SAHA";
            this.colFieldName.MinimumWidth = 90;
            this.colFieldName.Name = "colFieldName";
            this.colFieldName.ReadOnly = true;
            this.colFieldName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colFieldType
            // 
            this.colFieldType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFieldType.FillWeight = 90F;
            this.colFieldType.HeaderText = "TİP";
            this.colFieldType.MinimumWidth = 90;
            this.colFieldType.Name = "colFieldType";
            this.colFieldType.ReadOnly = true;
            this.colFieldType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colDayPrice
            // 
            this.colDayPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDayPrice.FillWeight = 95F;
            this.colDayPrice.HeaderText = "GÜNDÜZ (₺)";
            this.colDayPrice.MinimumWidth = 95;
            this.colDayPrice.Name = "colDayPrice";
            this.colDayPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colNightPrice
            // 
            this.colNightPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNightPrice.FillWeight = 95F;
            this.colNightPrice.HeaderText = "AKŞAM (₺)";
            this.colNightPrice.MinimumWidth = 95;
            this.colNightPrice.Name = "colNightPrice";
            this.colNightPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // pnlNotifyCard
            // 
            this.pnlNotifyCard.Controls.Add(this.lblNotifyTitle);
            this.pnlNotifyCard.Controls.Add(this.chkNotifyNewReservation);
            this.pnlNotifyCard.Controls.Add(this.chkNotifyPayment);
            this.pnlNotifyCard.Controls.Add(this.chkNotifyMaintenance);
            this.pnlNotifyCard.Controls.Add(this.chkSmsReminder);
            this.pnlNotifyCard.Controls.Add(this.lblReminder);
            this.pnlNotifyCard.Controls.Add(this.numReminderMinutes);
            this.pnlNotifyCard.BackColor = System.Drawing.Color.White;
            this.pnlNotifyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotifyCard.Location = new System.Drawing.Point(0, 0);
            this.pnlNotifyCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlNotifyCard.Name = "pnlNotifyCard";
            this.pnlNotifyCard.Size = new System.Drawing.Size(485, 260);
            this.pnlNotifyCard.TabIndex = 3;
            this.pnlNotifyCard.Tag = "card";
            // 
            // lblNotifyTitle
            // 
            this.lblNotifyTitle.AutoSize = true;
            this.lblNotifyTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNotifyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblNotifyTitle.Location = new System.Drawing.Point(18, 14);
            this.lblNotifyTitle.Name = "lblNotifyTitle";
            this.lblNotifyTitle.TabIndex = 0;
            this.lblNotifyTitle.Text = "◉  Bildirim Ayarları";
            // 
            // chkNotifyNewReservation
            // 
            this.chkNotifyNewReservation.AutoSize = true;
            this.chkNotifyNewReservation.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNotifyNewReservation.Checked = true;
            this.chkNotifyNewReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyNewReservation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkNotifyNewReservation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkNotifyNewReservation.Location = new System.Drawing.Point(18, 50);
            this.chkNotifyNewReservation.Name = "chkNotifyNewReservation";
            this.chkNotifyNewReservation.TabIndex = 1;
            this.chkNotifyNewReservation.Text = "Yeni rezervasyon bildirimi";
            this.chkNotifyNewReservation.UseVisualStyleBackColor = true;
            // 
            // chkNotifyPayment
            // 
            this.chkNotifyPayment.AutoSize = true;
            this.chkNotifyPayment.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNotifyPayment.Checked = true;
            this.chkNotifyPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyPayment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkNotifyPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkNotifyPayment.Location = new System.Drawing.Point(18, 78);
            this.chkNotifyPayment.Name = "chkNotifyPayment";
            this.chkNotifyPayment.TabIndex = 2;
            this.chkNotifyPayment.Text = "Bekleyen ödeme bildirimi";
            this.chkNotifyPayment.UseVisualStyleBackColor = true;
            // 
            // chkNotifyMaintenance
            // 
            this.chkNotifyMaintenance.AutoSize = true;
            this.chkNotifyMaintenance.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNotifyMaintenance.Checked = true;
            this.chkNotifyMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkNotifyMaintenance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkNotifyMaintenance.Location = new System.Drawing.Point(18, 106);
            this.chkNotifyMaintenance.Name = "chkNotifyMaintenance";
            this.chkNotifyMaintenance.TabIndex = 3;
            this.chkNotifyMaintenance.Text = "Saha bakım bildirimi";
            this.chkNotifyMaintenance.UseVisualStyleBackColor = true;
            // 
            // chkSmsReminder
            // 
            this.chkSmsReminder.AutoSize = true;
            this.chkSmsReminder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkSmsReminder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSmsReminder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkSmsReminder.Location = new System.Drawing.Point(18, 134);
            this.chkSmsReminder.Name = "chkSmsReminder";
            this.chkSmsReminder.TabIndex = 4;
            this.chkSmsReminder.Text = "Müşterilere SMS hatırlatma (ileride)";
            this.chkSmsReminder.UseVisualStyleBackColor = true;
            // 
            // lblReminder
            // 
            this.lblReminder.AutoSize = true;
            this.lblReminder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblReminder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblReminder.Location = new System.Drawing.Point(18, 170);
            this.lblReminder.Name = "lblReminder";
            this.lblReminder.TabIndex = 5;
            this.lblReminder.Text = "Hatırlatma süresi (dakika)";
            // 
            // numReminderMinutes
            // 
            this.numReminderMinutes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numReminderMinutes.Increment = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numReminderMinutes.Location = new System.Drawing.Point(18, 192);
            this.numReminderMinutes.Maximum = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numReminderMinutes.Name = "numReminderMinutes";
            this.numReminderMinutes.Size = new System.Drawing.Size(120, 26);
            this.numReminderMinutes.TabIndex = 6;
            this.numReminderMinutes.ThousandsSeparator = true;
            this.numReminderMinutes.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlGap.Location = new System.Drawing.Point(0, 537);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap.TabIndex = 1;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblSettingsInfo);
            this.pnlFooter.Controls.Add(this.btnResetSettings);
            this.pnlFooter.Controls.Add(this.btnSaveSettings);
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 552);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1000, 64);
            this.pnlFooter.TabIndex = 2;
            this.pnlFooter.Tag = "card";
            // 
            // lblSettingsInfo
            // 
            this.lblSettingsInfo.AutoSize = true;
            this.lblSettingsInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSettingsInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSettingsInfo.Location = new System.Drawing.Point(20, 22);
            this.lblSettingsInfo.Name = "lblSettingsInfo";
            this.lblSettingsInfo.TabIndex = 0;
            this.lblSettingsInfo.Text = "ℹ  Ayarlar SQL Server veritabanındaki Ayarlar tablosuna kaydedilir.";
            // 
            // btnResetSettings
            // 
            this.btnResetSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetSettings.BackColor = System.Drawing.Color.White;
            this.btnResetSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnResetSettings.FlatAppearance.BorderSize = 1;
            this.btnResetSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnResetSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResetSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnResetSettings.Location = new System.Drawing.Point(690, 13);
            this.btnResetSettings.Name = "btnResetSettings";
            this.btnResetSettings.Size = new System.Drawing.Size(140, 38);
            this.btnResetSettings.TabIndex = 1;
            this.btnResetSettings.Text = "Varsayılana Dön";
            this.btnResetSettings.UseVisualStyleBackColor = false;
            this.btnResetSettings.Click += new System.EventHandler(this.btnResetSettings_Click);
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSaveSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSaveSettings.ForeColor = System.Drawing.Color.White;
            this.btnSaveSettings.Location = new System.Drawing.Point(840, 13);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(140, 38);
            this.btnSaveSettings.TabIndex = 2;
            this.btnSaveSettings.Text = "✔  Kaydet";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // FrmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.tlpSettings);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmSettings";
            this.ShowInTaskbar = false;
            this.Text = "Ayarlar";
            this.Load += new System.EventHandler(this.FrmSettings_Load);
            this.tlpSettings.ResumeLayout(false);
            this.tlpSettings.PerformLayout();
            this.pnlBusinessCard.ResumeLayout(false);
            this.pnlBusinessCard.PerformLayout();
            this.pnlHoursCard.ResumeLayout(false);
            this.pnlHoursCard.PerformLayout();
            this.pnlPricesCard.ResumeLayout(false);
            this.pnlPricesCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFieldPrices)).EndInit();
            this.pnlNotifyCard.ResumeLayout(false);
            this.pnlNotifyCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReminderMinutes)).EndInit();
            this.pnlGap.ResumeLayout(false);
            this.pnlGap.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpSettings;
        private System.Windows.Forms.Panel pnlBusinessCard;
        private System.Windows.Forms.Label lblBusinessTitle;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.TextBox txtBusinessName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel pnlHoursCard;
        private System.Windows.Forms.Label lblHoursTitle;
        private System.Windows.Forms.Label lblOpenTime;
        private System.Windows.Forms.ComboBox cmbOpenTime;
        private System.Windows.Forms.Label lblCloseTime;
        private System.Windows.Forms.ComboBox cmbCloseTime;
        private System.Windows.Forms.CheckBox chkOpenWeekends;
        private System.Windows.Forms.CheckBox chkHolidayOpen;
        private System.Windows.Forms.Label lblSlotDuration;
        private System.Windows.Forms.ComboBox cmbSlotDuration;
        private System.Windows.Forms.Label lblHoursInfo;
        private System.Windows.Forms.Panel pnlPricesCard;
        private System.Windows.Forms.Label lblPricesTitle;
        private System.Windows.Forms.DataGridView dgvFieldPrices;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFieldName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFieldType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDayPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNightPrice;
        private System.Windows.Forms.Panel pnlNotifyCard;
        private System.Windows.Forms.Label lblNotifyTitle;
        private System.Windows.Forms.CheckBox chkNotifyNewReservation;
        private System.Windows.Forms.CheckBox chkNotifyPayment;
        private System.Windows.Forms.CheckBox chkNotifyMaintenance;
        private System.Windows.Forms.CheckBox chkSmsReminder;
        private System.Windows.Forms.Label lblReminder;
        private System.Windows.Forms.NumericUpDown numReminderMinutes;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblSettingsInfo;
        private System.Windows.Forms.Button btnResetSettings;
        private System.Windows.Forms.Button btnSaveSettings;
    }
}
