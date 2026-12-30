namespace HaliSahaYonetim.Forms
{
    partial class FrmDashboard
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
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTodayCard = new System.Windows.Forms.Panel();
            this.dgvToday = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTodayHeader = new System.Windows.Forms.Panel();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.lblTodayCount = new System.Windows.Forms.Label();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.pnlGapRight = new System.Windows.Forms.Panel();
            this.pnlNotifications = new System.Windows.Forms.Panel();
            this.flpNotifications = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNotificationsTitle = new System.Windows.Forms.Label();
            this.pnlGap3 = new System.Windows.Forms.Panel();
            this.pnlFieldSection = new System.Windows.Forms.Panel();
            this.tlpFieldStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblFieldStatusTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTodayReservations = new System.Windows.Forms.Panel();
            this.lblTodayReservationsIcon = new System.Windows.Forms.Label();
            this.lblTodayReservationsTitle = new System.Windows.Forms.Label();
            this.lblTodayReservationsValue = new System.Windows.Forms.Label();
            this.lblTodayReservationsDesc = new System.Windows.Forms.Label();
            this.pnlBusyFields = new System.Windows.Forms.Panel();
            this.lblBusyFieldsIcon = new System.Windows.Forms.Label();
            this.lblBusyFieldsTitle = new System.Windows.Forms.Label();
            this.lblBusyFieldsValue = new System.Windows.Forms.Label();
            this.lblBusyFieldsDesc = new System.Windows.Forms.Label();
            this.pnlAvailableFields = new System.Windows.Forms.Panel();
            this.lblAvailableFieldsIcon = new System.Windows.Forms.Label();
            this.lblAvailableFieldsTitle = new System.Windows.Forms.Label();
            this.lblAvailableFieldsValue = new System.Windows.Forms.Label();
            this.lblAvailableFieldsDesc = new System.Windows.Forms.Label();
            this.pnlTodayIncome = new System.Windows.Forms.Panel();
            this.lblTodayIncomeIcon = new System.Windows.Forms.Label();
            this.lblTodayIncomeTitle = new System.Windows.Forms.Label();
            this.lblTodayIncomeValue = new System.Windows.Forms.Label();
            this.lblTodayIncomeDesc = new System.Windows.Forms.Label();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblWelcomeSubtitle = new System.Windows.Forms.Label();
            this.btnQuickCalendar = new System.Windows.Forms.Button();
            this.btnNewReservation = new System.Windows.Forms.Button();
            this.pnlBottom.SuspendLayout();
            this.pnlTodayCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).BeginInit();
            this.pnlTodayHeader.SuspendLayout();
            this.pnlGapRight.SuspendLayout();
            this.pnlNotifications.SuspendLayout();
            this.flpNotifications.SuspendLayout();
            this.pnlGap3.SuspendLayout();
            this.pnlFieldSection.SuspendLayout();
            this.tlpFieldStatus.SuspendLayout();
            this.pnlGap2.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTodayReservations.SuspendLayout();
            this.pnlBusyFields.SuspendLayout();
            this.pnlAvailableFields.SuspendLayout();
            this.pnlTodayIncome.SuspendLayout();
            this.pnlGap1.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.pnlTodayCard);
            this.pnlBottom.Controls.Add(this.pnlGapRight);
            this.pnlBottom.Controls.Add(this.pnlNotifications);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(0, 344);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1000, 272);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlTodayCard
            // 
            this.pnlTodayCard.Controls.Add(this.dgvToday);
            this.pnlTodayCard.Controls.Add(this.pnlTodayHeader);
            this.pnlTodayCard.BackColor = System.Drawing.Color.White;
            this.pnlTodayCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTodayCard.Location = new System.Drawing.Point(0, 0);
            this.pnlTodayCard.Name = "pnlTodayCard";
            this.pnlTodayCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlTodayCard.Size = new System.Drawing.Size(685, 272);
            this.pnlTodayCard.TabIndex = 0;
            this.pnlTodayCard.Tag = "card";
            // 
            // dgvToday
            // 
            this.dgvToday.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colField,
            this.colCustomer,
            this.colTeam,
            this.colPhone,
            this.colStatus,
            this.colPayment,
            this.colAction});
            this.dgvToday.AllowUserToAddRows = false;
            this.dgvToday.AllowUserToDeleteRows = false;
            this.dgvToday.AllowUserToResizeRows = false;
            this.dgvToday.BackgroundColor = System.Drawing.Color.White;
            this.dgvToday.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvToday.ColumnHeadersHeight = 42;
            this.dgvToday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvToday.Location = new System.Drawing.Point(16, 52);
            this.dgvToday.MultiSelect = false;
            this.dgvToday.Name = "dgvToday";
            this.dgvToday.ReadOnly = true;
            this.dgvToday.RowHeadersVisible = false;
            this.dgvToday.RowTemplate.Height = 42;
            this.dgvToday.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvToday.Size = new System.Drawing.Size(653, 208);
            this.dgvToday.TabIndex = 0;
            this.dgvToday.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvToday_CellClick);
            // 
            // colTime
            // 
            this.colTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTime.FillWeight = 85F;
            this.colTime.HeaderText = "SAAT";
            this.colTime.MinimumWidth = 85;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            this.colTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colField
            // 
            this.colField.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colField.FillWeight = 55F;
            this.colField.HeaderText = "SAHA";
            this.colField.MinimumWidth = 55;
            this.colField.Name = "colField";
            this.colField.ReadOnly = true;
            this.colField.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colCustomer
            // 
            this.colCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCustomer.FillWeight = 130F;
            this.colCustomer.HeaderText = "MÜŞTERİ";
            this.colCustomer.MinimumWidth = 95;
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            this.colCustomer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colTeam
            // 
            this.colTeam.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTeam.FillWeight = 110F;
            this.colTeam.HeaderText = "TAKIM";
            this.colTeam.MinimumWidth = 85;
            this.colTeam.Name = "colTeam";
            this.colTeam.ReadOnly = true;
            this.colTeam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colPhone
            // 
            this.colPhone.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPhone.FillWeight = 95F;
            this.colPhone.HeaderText = "TELEFON";
            this.colPhone.MinimumWidth = 95;
            this.colPhone.Name = "colPhone";
            this.colPhone.ReadOnly = true;
            this.colPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colStatus
            // 
            this.colStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colStatus.FillWeight = 85F;
            this.colStatus.HeaderText = "DURUM";
            this.colStatus.MinimumWidth = 85;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colPayment
            // 
            this.colPayment.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPayment.FillWeight = 80F;
            this.colPayment.HeaderText = "ÖDEME";
            this.colPayment.MinimumWidth = 80;
            this.colPayment.Name = "colPayment";
            this.colPayment.ReadOnly = true;
            this.colPayment.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colAction
            // 
            this.colAction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colAction.FillWeight = 45F;
            this.colAction.HeaderText = "İŞLEM";
            this.colAction.MinimumWidth = 45;
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // pnlTodayHeader
            // 
            this.pnlTodayHeader.Controls.Add(this.lblTodayTitle);
            this.pnlTodayHeader.Controls.Add(this.lblTodayCount);
            this.pnlTodayHeader.Controls.Add(this.btnViewAll);
            this.pnlTodayHeader.BackColor = System.Drawing.Color.White;
            this.pnlTodayHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTodayHeader.Location = new System.Drawing.Point(16, 12);
            this.pnlTodayHeader.Name = "pnlTodayHeader";
            this.pnlTodayHeader.Size = new System.Drawing.Size(653, 40);
            this.pnlTodayHeader.TabIndex = 1;
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTodayTitle.Location = new System.Drawing.Point(0, 6);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "▦  Bugünkü Rezervasyonlar";
            // 
            // lblTodayCount
            // 
            this.lblTodayCount.AutoSize = true;
            this.lblTodayCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayCount.Location = new System.Drawing.Point(245, 10);
            this.lblTodayCount.Name = "lblTodayCount";
            this.lblTodayCount.TabIndex = 1;
            this.lblTodayCount.Text = "0 kayıt";
            // 
            // btnViewAll
            // 
            this.btnViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewAll.BackColor = System.Drawing.Color.White;
            this.btnViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAll.FlatAppearance.BorderSize = 0;
            this.btnViewAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnViewAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnViewAll.Location = new System.Drawing.Point(523, 3);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(130, 32);
            this.btnViewAll.TabIndex = 2;
            this.btnViewAll.Text = "Tümünü Gör  →";
            this.btnViewAll.UseVisualStyleBackColor = false;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // pnlGapRight
            // 
            this.pnlGapRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapRight.Location = new System.Drawing.Point(685, 0);
            this.pnlGapRight.Name = "pnlGapRight";
            this.pnlGapRight.Size = new System.Drawing.Size(15, 272);
            this.pnlGapRight.TabIndex = 1;
            // 
            // pnlNotifications
            // 
            this.pnlNotifications.Controls.Add(this.flpNotifications);
            this.pnlNotifications.Controls.Add(this.lblNotificationsTitle);
            this.pnlNotifications.BackColor = System.Drawing.Color.White;
            this.pnlNotifications.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNotifications.Location = new System.Drawing.Point(700, 0);
            this.pnlNotifications.Name = "pnlNotifications";
            this.pnlNotifications.Padding = new System.Windows.Forms.Padding(16, 12, 12, 12);
            this.pnlNotifications.Size = new System.Drawing.Size(300, 272);
            this.pnlNotifications.TabIndex = 2;
            this.pnlNotifications.Tag = "card";
            // 
            // flpNotifications
            // 
            this.flpNotifications.AutoScroll = true;
            this.flpNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpNotifications.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpNotifications.Location = new System.Drawing.Point(16, 48);
            this.flpNotifications.Name = "flpNotifications";
            this.flpNotifications.Size = new System.Drawing.Size(272, 212);
            this.flpNotifications.TabIndex = 0;
            this.flpNotifications.WrapContents = false;
            // 
            // lblNotificationsTitle
            // 
            this.lblNotificationsTitle.AutoSize = false;
            this.lblNotificationsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotificationsTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNotificationsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblNotificationsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblNotificationsTitle.Name = "lblNotificationsTitle";
            this.lblNotificationsTitle.Size = new System.Drawing.Size(300, 36);
            this.lblNotificationsTitle.TabIndex = 1;
            this.lblNotificationsTitle.Text = "◉  Bildirimler";
            this.lblNotificationsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGap3
            // 
            this.pnlGap3.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap3.Location = new System.Drawing.Point(0, 329);
            this.pnlGap3.Name = "pnlGap3";
            this.pnlGap3.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap3.TabIndex = 1;
            // 
            // pnlFieldSection
            // 
            this.pnlFieldSection.Controls.Add(this.tlpFieldStatus);
            this.pnlFieldSection.Controls.Add(this.lblFieldStatusTitle);
            this.pnlFieldSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFieldSection.Location = new System.Drawing.Point(0, 201);
            this.pnlFieldSection.Name = "pnlFieldSection";
            this.pnlFieldSection.Size = new System.Drawing.Size(1000, 128);
            this.pnlFieldSection.TabIndex = 2;
            // 
            // tlpFieldStatus
            // 
            this.tlpFieldStatus.ColumnCount = 4;
            this.tlpFieldStatus.RowCount = 1;
            this.tlpFieldStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpFieldStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpFieldStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpFieldStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpFieldStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFieldStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFieldStatus.Location = new System.Drawing.Point(0, 28);
            this.tlpFieldStatus.Name = "tlpFieldStatus";
            this.tlpFieldStatus.Size = new System.Drawing.Size(1000, 100);
            this.tlpFieldStatus.TabIndex = 0;
            // 
            // lblFieldStatusTitle
            // 
            this.lblFieldStatusTitle.AutoSize = false;
            this.lblFieldStatusTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFieldStatusTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldStatusTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFieldStatusTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFieldStatusTitle.Name = "lblFieldStatusTitle";
            this.lblFieldStatusTitle.Size = new System.Drawing.Size(1000, 28);
            this.lblFieldStatusTitle.TabIndex = 1;
            this.lblFieldStatusTitle.Text = "⚽  Saha Durumu";
            this.lblFieldStatusTitle.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 186);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap2.TabIndex = 3;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.RowCount = 1;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Controls.Add(this.pnlTodayReservations, 0, 0);
            this.tlpStats.Controls.Add(this.pnlBusyFields, 1, 0);
            this.tlpStats.Controls.Add(this.pnlAvailableFields, 2, 0);
            this.tlpStats.Controls.Add(this.pnlTodayIncome, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(0, 76);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.Size = new System.Drawing.Size(1000, 110);
            this.tlpStats.TabIndex = 4;
            // 
            // pnlTodayReservations
            // 
            this.pnlTodayReservations.Controls.Add(this.lblTodayReservationsIcon);
            this.pnlTodayReservations.Controls.Add(this.lblTodayReservationsTitle);
            this.pnlTodayReservations.Controls.Add(this.lblTodayReservationsValue);
            this.pnlTodayReservations.Controls.Add(this.lblTodayReservationsDesc);
            this.pnlTodayReservations.BackColor = System.Drawing.Color.White;
            this.pnlTodayReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTodayReservations.Location = new System.Drawing.Point(0, 0);
            this.pnlTodayReservations.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlTodayReservations.Name = "pnlTodayReservations";
            this.pnlTodayReservations.Size = new System.Drawing.Size(235, 110);
            this.pnlTodayReservations.TabIndex = 0;
            this.pnlTodayReservations.Tag = "card";
            // 
            // lblTodayReservationsIcon
            // 
            this.lblTodayReservationsIcon.AutoSize = false;
            this.lblTodayReservationsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblTodayReservationsIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayReservationsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTodayReservationsIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTodayReservationsIcon.Name = "lblTodayReservationsIcon";
            this.lblTodayReservationsIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTodayReservationsIcon.TabIndex = 0;
            this.lblTodayReservationsIcon.Tag = "card";
            this.lblTodayReservationsIcon.Text = "📅";
            this.lblTodayReservationsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodayReservationsTitle
            // 
            this.lblTodayReservationsTitle.AutoSize = true;
            this.lblTodayReservationsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayReservationsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayReservationsTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTodayReservationsTitle.Name = "lblTodayReservationsTitle";
            this.lblTodayReservationsTitle.TabIndex = 1;
            this.lblTodayReservationsTitle.Text = "BUGÜNKÜ REZERVASYON";
            // 
            // lblTodayReservationsValue
            // 
            this.lblTodayReservationsValue.AutoSize = true;
            this.lblTodayReservationsValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayReservationsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTodayReservationsValue.Location = new System.Drawing.Point(76, 38);
            this.lblTodayReservationsValue.Name = "lblTodayReservationsValue";
            this.lblTodayReservationsValue.TabIndex = 2;
            this.lblTodayReservationsValue.Text = "0";
            // 
            // lblTodayReservationsDesc
            // 
            this.lblTodayReservationsDesc.AutoSize = true;
            this.lblTodayReservationsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayReservationsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayReservationsDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTodayReservationsDesc.Name = "lblTodayReservationsDesc";
            this.lblTodayReservationsDesc.TabIndex = 3;
            this.lblTodayReservationsDesc.Text = "İptaller hariç";
            // 
            // pnlBusyFields
            // 
            this.pnlBusyFields.Controls.Add(this.lblBusyFieldsIcon);
            this.pnlBusyFields.Controls.Add(this.lblBusyFieldsTitle);
            this.pnlBusyFields.Controls.Add(this.lblBusyFieldsValue);
            this.pnlBusyFields.Controls.Add(this.lblBusyFieldsDesc);
            this.pnlBusyFields.BackColor = System.Drawing.Color.White;
            this.pnlBusyFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBusyFields.Location = new System.Drawing.Point(0, 0);
            this.pnlBusyFields.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlBusyFields.Name = "pnlBusyFields";
            this.pnlBusyFields.Size = new System.Drawing.Size(235, 110);
            this.pnlBusyFields.TabIndex = 1;
            this.pnlBusyFields.Tag = "card";
            // 
            // lblBusyFieldsIcon
            // 
            this.lblBusyFieldsIcon.AutoSize = false;
            this.lblBusyFieldsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblBusyFieldsIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusyFieldsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblBusyFieldsIcon.Location = new System.Drawing.Point(18, 18);
            this.lblBusyFieldsIcon.Name = "lblBusyFieldsIcon";
            this.lblBusyFieldsIcon.Size = new System.Drawing.Size(48, 48);
            this.lblBusyFieldsIcon.TabIndex = 0;
            this.lblBusyFieldsIcon.Tag = "card";
            this.lblBusyFieldsIcon.Text = "⚽";
            this.lblBusyFieldsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBusyFieldsTitle
            // 
            this.lblBusyFieldsTitle.AutoSize = true;
            this.lblBusyFieldsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusyFieldsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblBusyFieldsTitle.Location = new System.Drawing.Point(78, 20);
            this.lblBusyFieldsTitle.Name = "lblBusyFieldsTitle";
            this.lblBusyFieldsTitle.TabIndex = 1;
            this.lblBusyFieldsTitle.Text = "DOLU SAHALAR";
            // 
            // lblBusyFieldsValue
            // 
            this.lblBusyFieldsValue.AutoSize = true;
            this.lblBusyFieldsValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusyFieldsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblBusyFieldsValue.Location = new System.Drawing.Point(76, 38);
            this.lblBusyFieldsValue.Name = "lblBusyFieldsValue";
            this.lblBusyFieldsValue.TabIndex = 2;
            this.lblBusyFieldsValue.Text = "0";
            // 
            // lblBusyFieldsDesc
            // 
            this.lblBusyFieldsDesc.AutoSize = true;
            this.lblBusyFieldsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBusyFieldsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblBusyFieldsDesc.Location = new System.Drawing.Point(19, 80);
            this.lblBusyFieldsDesc.Name = "lblBusyFieldsDesc";
            this.lblBusyFieldsDesc.TabIndex = 3;
            this.lblBusyFieldsDesc.Text = "Şu anda oyun oynanıyor";
            // 
            // pnlAvailableFields
            // 
            this.pnlAvailableFields.Controls.Add(this.lblAvailableFieldsIcon);
            this.pnlAvailableFields.Controls.Add(this.lblAvailableFieldsTitle);
            this.pnlAvailableFields.Controls.Add(this.lblAvailableFieldsValue);
            this.pnlAvailableFields.Controls.Add(this.lblAvailableFieldsDesc);
            this.pnlAvailableFields.BackColor = System.Drawing.Color.White;
            this.pnlAvailableFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAvailableFields.Location = new System.Drawing.Point(0, 0);
            this.pnlAvailableFields.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlAvailableFields.Name = "pnlAvailableFields";
            this.pnlAvailableFields.Size = new System.Drawing.Size(235, 110);
            this.pnlAvailableFields.TabIndex = 2;
            this.pnlAvailableFields.Tag = "card";
            // 
            // lblAvailableFieldsIcon
            // 
            this.lblAvailableFieldsIcon.AutoSize = false;
            this.lblAvailableFieldsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblAvailableFieldsIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAvailableFieldsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblAvailableFieldsIcon.Location = new System.Drawing.Point(18, 18);
            this.lblAvailableFieldsIcon.Name = "lblAvailableFieldsIcon";
            this.lblAvailableFieldsIcon.Size = new System.Drawing.Size(48, 48);
            this.lblAvailableFieldsIcon.TabIndex = 0;
            this.lblAvailableFieldsIcon.Tag = "card";
            this.lblAvailableFieldsIcon.Text = "🏟";
            this.lblAvailableFieldsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAvailableFieldsTitle
            // 
            this.lblAvailableFieldsTitle.AutoSize = true;
            this.lblAvailableFieldsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAvailableFieldsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAvailableFieldsTitle.Location = new System.Drawing.Point(78, 20);
            this.lblAvailableFieldsTitle.Name = "lblAvailableFieldsTitle";
            this.lblAvailableFieldsTitle.TabIndex = 1;
            this.lblAvailableFieldsTitle.Text = "MÜSAİT SAHALAR";
            // 
            // lblAvailableFieldsValue
            // 
            this.lblAvailableFieldsValue.AutoSize = true;
            this.lblAvailableFieldsValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAvailableFieldsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAvailableFieldsValue.Location = new System.Drawing.Point(76, 38);
            this.lblAvailableFieldsValue.Name = "lblAvailableFieldsValue";
            this.lblAvailableFieldsValue.TabIndex = 2;
            this.lblAvailableFieldsValue.Text = "0";
            // 
            // lblAvailableFieldsDesc
            // 
            this.lblAvailableFieldsDesc.AutoSize = true;
            this.lblAvailableFieldsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAvailableFieldsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAvailableFieldsDesc.Location = new System.Drawing.Point(19, 80);
            this.lblAvailableFieldsDesc.Name = "lblAvailableFieldsDesc";
            this.lblAvailableFieldsDesc.TabIndex = 3;
            this.lblAvailableFieldsDesc.Text = "Hemen kiralanabilir";
            // 
            // pnlTodayIncome
            // 
            this.pnlTodayIncome.Controls.Add(this.lblTodayIncomeIcon);
            this.pnlTodayIncome.Controls.Add(this.lblTodayIncomeTitle);
            this.pnlTodayIncome.Controls.Add(this.lblTodayIncomeValue);
            this.pnlTodayIncome.Controls.Add(this.lblTodayIncomeDesc);
            this.pnlTodayIncome.BackColor = System.Drawing.Color.White;
            this.pnlTodayIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTodayIncome.Location = new System.Drawing.Point(0, 0);
            this.pnlTodayIncome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTodayIncome.Name = "pnlTodayIncome";
            this.pnlTodayIncome.Size = new System.Drawing.Size(235, 110);
            this.pnlTodayIncome.TabIndex = 3;
            this.pnlTodayIncome.Tag = "card";
            // 
            // lblTodayIncomeIcon
            // 
            this.lblTodayIncomeIcon.AutoSize = false;
            this.lblTodayIncomeIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.lblTodayIncomeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayIncomeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(51)))), ((int)(((byte)(234)))));
            this.lblTodayIncomeIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTodayIncomeIcon.Name = "lblTodayIncomeIcon";
            this.lblTodayIncomeIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTodayIncomeIcon.TabIndex = 0;
            this.lblTodayIncomeIcon.Tag = "card";
            this.lblTodayIncomeIcon.Text = "💰";
            this.lblTodayIncomeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodayIncomeTitle
            // 
            this.lblTodayIncomeTitle.AutoSize = true;
            this.lblTodayIncomeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayIncomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayIncomeTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTodayIncomeTitle.Name = "lblTodayIncomeTitle";
            this.lblTodayIncomeTitle.TabIndex = 1;
            this.lblTodayIncomeTitle.Text = "BUGÜNKÜ GELİR";
            // 
            // lblTodayIncomeValue
            // 
            this.lblTodayIncomeValue.AutoSize = true;
            this.lblTodayIncomeValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayIncomeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTodayIncomeValue.Location = new System.Drawing.Point(76, 38);
            this.lblTodayIncomeValue.Name = "lblTodayIncomeValue";
            this.lblTodayIncomeValue.TabIndex = 2;
            this.lblTodayIncomeValue.Text = "₺0";
            // 
            // lblTodayIncomeDesc
            // 
            this.lblTodayIncomeDesc.AutoSize = true;
            this.lblTodayIncomeDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayIncomeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayIncomeDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTodayIncomeDesc.Name = "lblTodayIncomeDesc";
            this.lblTodayIncomeDesc.TabIndex = 3;
            this.lblTodayIncomeDesc.Text = "Tahsil edilen ödemeler";
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 64);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(1000, 12);
            this.pnlGap1.TabIndex = 5;
            // 
            // pnlWelcome
            // 
            this.pnlWelcome.Controls.Add(this.lblWelcome);
            this.pnlWelcome.Controls.Add(this.lblWelcomeSubtitle);
            this.pnlWelcome.Controls.Add(this.btnQuickCalendar);
            this.pnlWelcome.Controls.Add(this.btnNewReservation);
            this.pnlWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWelcome.Location = new System.Drawing.Point(0, 0);
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Size = new System.Drawing.Size(1000, 64);
            this.pnlWelcome.TabIndex = 6;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Hoş Geldiniz";
            // 
            // lblWelcomeSubtitle
            // 
            this.lblWelcomeSubtitle.AutoSize = true;
            this.lblWelcomeSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWelcomeSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblWelcomeSubtitle.Location = new System.Drawing.Point(2, 40);
            this.lblWelcomeSubtitle.Name = "lblWelcomeSubtitle";
            this.lblWelcomeSubtitle.TabIndex = 1;
            this.lblWelcomeSubtitle.Text = "Halı Saha Yönetim Sistemi  •  İşte bugünün özeti";
            // 
            // btnQuickCalendar
            // 
            this.btnQuickCalendar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickCalendar.BackColor = System.Drawing.Color.White;
            this.btnQuickCalendar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickCalendar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnQuickCalendar.FlatAppearance.BorderSize = 1;
            this.btnQuickCalendar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnQuickCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickCalendar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQuickCalendar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnQuickCalendar.Location = new System.Drawing.Point(684, 10);
            this.btnQuickCalendar.Name = "btnQuickCalendar";
            this.btnQuickCalendar.Size = new System.Drawing.Size(140, 42);
            this.btnQuickCalendar.TabIndex = 2;
            this.btnQuickCalendar.Text = "⊞  Takvim";
            this.btnQuickCalendar.UseVisualStyleBackColor = false;
            this.btnQuickCalendar.Click += new System.EventHandler(this.btnQuickCalendar_Click);
            // 
            // btnNewReservation
            // 
            this.btnNewReservation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewReservation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnNewReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewReservation.FlatAppearance.BorderSize = 0;
            this.btnNewReservation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnNewReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewReservation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNewReservation.ForeColor = System.Drawing.Color.White;
            this.btnNewReservation.Location = new System.Drawing.Point(830, 10);
            this.btnNewReservation.Name = "btnNewReservation";
            this.btnNewReservation.Size = new System.Drawing.Size(170, 42);
            this.btnNewReservation.TabIndex = 3;
            this.btnNewReservation.Text = "+  Yeni Rezervasyon";
            this.btnNewReservation.UseVisualStyleBackColor = false;
            this.btnNewReservation.Click += new System.EventHandler(this.btnNewReservation_Click);
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlGap3);
            this.Controls.Add(this.pnlFieldSection);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.pnlWelcome);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmDashboard";
            this.ShowInTaskbar = false;
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlTodayCard.ResumeLayout(false);
            this.pnlTodayCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).EndInit();
            this.pnlTodayHeader.ResumeLayout(false);
            this.pnlTodayHeader.PerformLayout();
            this.pnlGapRight.ResumeLayout(false);
            this.pnlGapRight.PerformLayout();
            this.pnlNotifications.ResumeLayout(false);
            this.pnlNotifications.PerformLayout();
            this.flpNotifications.ResumeLayout(false);
            this.flpNotifications.PerformLayout();
            this.pnlGap3.ResumeLayout(false);
            this.pnlGap3.PerformLayout();
            this.pnlFieldSection.ResumeLayout(false);
            this.pnlFieldSection.PerformLayout();
            this.tlpFieldStatus.ResumeLayout(false);
            this.tlpFieldStatus.PerformLayout();
            this.pnlGap2.ResumeLayout(false);
            this.pnlGap2.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.tlpStats.PerformLayout();
            this.pnlTodayReservations.ResumeLayout(false);
            this.pnlTodayReservations.PerformLayout();
            this.pnlBusyFields.ResumeLayout(false);
            this.pnlBusyFields.PerformLayout();
            this.pnlAvailableFields.ResumeLayout(false);
            this.pnlAvailableFields.PerformLayout();
            this.pnlTodayIncome.ResumeLayout(false);
            this.pnlTodayIncome.PerformLayout();
            this.pnlGap1.ResumeLayout(false);
            this.pnlGap1.PerformLayout();
            this.pnlWelcome.ResumeLayout(false);
            this.pnlWelcome.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlTodayCard;
        private System.Windows.Forms.DataGridView dgvToday;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
        private System.Windows.Forms.Panel pnlTodayHeader;
        private System.Windows.Forms.Label lblTodayTitle;
        private System.Windows.Forms.Label lblTodayCount;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.Panel pnlGapRight;
        private System.Windows.Forms.Panel pnlNotifications;
        private System.Windows.Forms.FlowLayoutPanel flpNotifications;
        private System.Windows.Forms.Label lblNotificationsTitle;
        private System.Windows.Forms.Panel pnlGap3;
        private System.Windows.Forms.Panel pnlFieldSection;
        private System.Windows.Forms.TableLayoutPanel tlpFieldStatus;
        private System.Windows.Forms.Label lblFieldStatusTitle;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTodayReservations;
        private System.Windows.Forms.Label lblTodayReservationsIcon;
        private System.Windows.Forms.Label lblTodayReservationsTitle;
        private System.Windows.Forms.Label lblTodayReservationsValue;
        private System.Windows.Forms.Label lblTodayReservationsDesc;
        private System.Windows.Forms.Panel pnlBusyFields;
        private System.Windows.Forms.Label lblBusyFieldsIcon;
        private System.Windows.Forms.Label lblBusyFieldsTitle;
        private System.Windows.Forms.Label lblBusyFieldsValue;
        private System.Windows.Forms.Label lblBusyFieldsDesc;
        private System.Windows.Forms.Panel pnlAvailableFields;
        private System.Windows.Forms.Label lblAvailableFieldsIcon;
        private System.Windows.Forms.Label lblAvailableFieldsTitle;
        private System.Windows.Forms.Label lblAvailableFieldsValue;
        private System.Windows.Forms.Label lblAvailableFieldsDesc;
        private System.Windows.Forms.Panel pnlTodayIncome;
        private System.Windows.Forms.Label lblTodayIncomeIcon;
        private System.Windows.Forms.Label lblTodayIncomeTitle;
        private System.Windows.Forms.Label lblTodayIncomeValue;
        private System.Windows.Forms.Label lblTodayIncomeDesc;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblWelcomeSubtitle;
        private System.Windows.Forms.Button btnQuickCalendar;
        private System.Windows.Forms.Button btnNewReservation;
    }
}
