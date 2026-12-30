namespace HaliSahaYonetim.Forms
{
    partial class FrmAddReservation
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
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mtbPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblTeam = new System.Windows.Forms.Label();
            this.cmbTeam = new System.Windows.Forms.ComboBox();
            this.lblField = new System.Windows.Forms.Label();
            this.cmbField = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.cmbStartTime = new System.Windows.Forms.ComboBox();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.cmbEndTime = new System.Windows.Forms.ComboBox();
            this.lblHourlyFee = new System.Windows.Forms.Label();
            this.numHourlyFee = new System.Windows.Forms.NumericUpDown();
            this.lblTotalFee = new System.Windows.Forms.Label();
            this.txtTotalFee = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.pnlGapSummary = new System.Windows.Forms.Panel();
            this.pnlSummaryCard = new System.Windows.Forms.Panel();
            this.lblSummaryCaption = new System.Windows.Forms.Label();
            this.lblSumField = new System.Windows.Forms.Label();
            this.lblSumFieldType = new System.Windows.Forms.Label();
            this.pnlSumLine1 = new System.Windows.Forms.Panel();
            this.lblSumDate = new System.Windows.Forms.Label();
            this.lblSumTime = new System.Windows.Forms.Label();
            this.lblSumDuration = new System.Windows.Forms.Label();
            this.pnlSumLine2 = new System.Windows.Forms.Panel();
            this.lblSumFeeCaption = new System.Windows.Forms.Label();
            this.lblSumFee = new System.Windows.Forms.Label();
            this.lblSumPayment = new System.Windows.Forms.Label();
            this.lblSumAvailability = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.pnlFooterLine = new System.Windows.Forms.Panel();
            this.lblFooterHint = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderIcon = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.pnlBody.SuspendLayout();
            this.pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHourlyFee)).BeginInit();
            this.pnlGapSummary.SuspendLayout();
            this.pnlSummaryCard.SuspendLayout();
            this.pnlSumLine1.SuspendLayout();
            this.pnlSumLine2.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlFooterLine.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.pnlFormCard);
            this.pnlBody.Controls.Add(this.pnlGapSummary);
            this.pnlBody.Controls.Add(this.pnlSummaryCard);
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 72);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20);
            this.pnlBody.Size = new System.Drawing.Size(860, 456);
            this.pnlBody.TabIndex = 0;
            // 
            // pnlFormCard
            // 
            this.pnlFormCard.Controls.Add(this.lblCustomer);
            this.pnlFormCard.Controls.Add(this.cmbCustomer);
            this.pnlFormCard.Controls.Add(this.lblPhone);
            this.pnlFormCard.Controls.Add(this.mtbPhone);
            this.pnlFormCard.Controls.Add(this.lblTeam);
            this.pnlFormCard.Controls.Add(this.cmbTeam);
            this.pnlFormCard.Controls.Add(this.lblField);
            this.pnlFormCard.Controls.Add(this.cmbField);
            this.pnlFormCard.Controls.Add(this.lblDate);
            this.pnlFormCard.Controls.Add(this.dtpDate);
            this.pnlFormCard.Controls.Add(this.lblPaymentStatus);
            this.pnlFormCard.Controls.Add(this.cmbPaymentStatus);
            this.pnlFormCard.Controls.Add(this.lblStatus);
            this.pnlFormCard.Controls.Add(this.cmbStatus);
            this.pnlFormCard.Controls.Add(this.lblStartTime);
            this.pnlFormCard.Controls.Add(this.cmbStartTime);
            this.pnlFormCard.Controls.Add(this.lblEndTime);
            this.pnlFormCard.Controls.Add(this.cmbEndTime);
            this.pnlFormCard.Controls.Add(this.lblHourlyFee);
            this.pnlFormCard.Controls.Add(this.numHourlyFee);
            this.pnlFormCard.Controls.Add(this.lblTotalFee);
            this.pnlFormCard.Controls.Add(this.txtTotalFee);
            this.pnlFormCard.Controls.Add(this.lblNote);
            this.pnlFormCard.Controls.Add(this.txtNote);
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormCard.Location = new System.Drawing.Point(20, 20);
            this.pnlFormCard.Name = "pnlFormCard";
            this.pnlFormCard.Size = new System.Drawing.Size(530, 416);
            this.pnlFormCard.TabIndex = 0;
            this.pnlFormCard.Tag = "card";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblCustomer.Location = new System.Drawing.Point(20, 16);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Müşteri *";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(20, 38);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(230, 28);
            this.cmbCustomer.TabIndex = 1;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblPhone.Location = new System.Drawing.Point(270, 16);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "Telefon *";
            // 
            // mtbPhone
            // 
            this.mtbPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mtbPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mtbPhone.Location = new System.Drawing.Point(270, 38);
            this.mtbPhone.Mask = "0000 000 00 00";
            this.mtbPhone.Name = "mtbPhone";
            this.mtbPhone.Size = new System.Drawing.Size(230, 26);
            this.mtbPhone.TabIndex = 3;
            // 
            // lblTeam
            // 
            this.lblTeam.AutoSize = true;
            this.lblTeam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTeam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTeam.Location = new System.Drawing.Point(20, 76);
            this.lblTeam.Name = "lblTeam";
            this.lblTeam.TabIndex = 4;
            this.lblTeam.Text = "Takım";
            // 
            // cmbTeam
            // 
            this.cmbTeam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTeam.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbTeam.FormattingEnabled = true;
            this.cmbTeam.Location = new System.Drawing.Point(20, 98);
            this.cmbTeam.Name = "cmbTeam";
            this.cmbTeam.Size = new System.Drawing.Size(230, 28);
            this.cmbTeam.TabIndex = 5;
            // 
            // lblField
            // 
            this.lblField.AutoSize = true;
            this.lblField.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblField.Location = new System.Drawing.Point(270, 76);
            this.lblField.Name = "lblField";
            this.lblField.TabIndex = 6;
            this.lblField.Text = "Saha *";
            // 
            // cmbField
            // 
            this.cmbField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbField.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbField.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbField.FormattingEnabled = true;
            this.cmbField.Location = new System.Drawing.Point(270, 98);
            this.cmbField.Name = "cmbField";
            this.cmbField.Size = new System.Drawing.Size(230, 28);
            this.cmbField.TabIndex = 7;
            this.cmbField.SelectedIndexChanged += new System.EventHandler(this.cmbField_SelectedIndexChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblDate.Location = new System.Drawing.Point(20, 136);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 8;
            this.lblDate.Text = "Tarih *";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDate.Location = new System.Drawing.Point(20, 158);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(230, 25);
            this.dtpDate.TabIndex = 9;
            this.dtpDate.ValueChanged += new System.EventHandler(this.Summary_Changed);
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblPaymentStatus.Location = new System.Drawing.Point(270, 136);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.TabIndex = 10;
            this.lblPaymentStatus.Text = "Ödeme Durumu";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Location = new System.Drawing.Point(270, 158);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(110, 28);
            this.cmbPaymentStatus.TabIndex = 11;
            this.cmbPaymentStatus.SelectedIndexChanged += new System.EventHandler(this.Summary_Changed);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStatus.Location = new System.Drawing.Point(390, 136);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Durum";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(390, 158);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(110, 28);
            this.cmbStatus.TabIndex = 13;
            // 
            // lblStartTime
            // 
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStartTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStartTime.Location = new System.Drawing.Point(20, 196);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.TabIndex = 14;
            this.lblStartTime.Text = "Başlangıç *";
            // 
            // cmbStartTime
            // 
            this.cmbStartTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStartTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStartTime.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbStartTime.FormattingEnabled = true;
            this.cmbStartTime.Location = new System.Drawing.Point(20, 218);
            this.cmbStartTime.Name = "cmbStartTime";
            this.cmbStartTime.Size = new System.Drawing.Size(110, 28);
            this.cmbStartTime.TabIndex = 15;
            this.cmbStartTime.SelectedIndexChanged += new System.EventHandler(this.cmbStartTime_SelectedIndexChanged);
            // 
            // lblEndTime
            // 
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEndTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEndTime.Location = new System.Drawing.Point(140, 196);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.TabIndex = 16;
            this.lblEndTime.Text = "Bitiş *";
            // 
            // cmbEndTime
            // 
            this.cmbEndTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEndTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEndTime.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbEndTime.FormattingEnabled = true;
            this.cmbEndTime.Location = new System.Drawing.Point(140, 218);
            this.cmbEndTime.Name = "cmbEndTime";
            this.cmbEndTime.Size = new System.Drawing.Size(110, 28);
            this.cmbEndTime.TabIndex = 17;
            this.cmbEndTime.SelectedIndexChanged += new System.EventHandler(this.Summary_Changed);
            // 
            // lblHourlyFee
            // 
            this.lblHourlyFee.AutoSize = true;
            this.lblHourlyFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHourlyFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblHourlyFee.Location = new System.Drawing.Point(270, 196);
            this.lblHourlyFee.Name = "lblHourlyFee";
            this.lblHourlyFee.TabIndex = 18;
            this.lblHourlyFee.Text = "Saatlik Ücret (₺)";
            // 
            // numHourlyFee
            // 
            this.numHourlyFee.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numHourlyFee.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numHourlyFee.Location = new System.Drawing.Point(270, 218);
            this.numHourlyFee.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numHourlyFee.Name = "numHourlyFee";
            this.numHourlyFee.Size = new System.Drawing.Size(110, 26);
            this.numHourlyFee.TabIndex = 19;
            this.numHourlyFee.ThousandsSeparator = true;
            this.numHourlyFee.ValueChanged += new System.EventHandler(this.Summary_Changed);
            // 
            // lblTotalFee
            // 
            this.lblTotalFee.AutoSize = true;
            this.lblTotalFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTotalFee.Location = new System.Drawing.Point(390, 196);
            this.lblTotalFee.Name = "lblTotalFee";
            this.lblTotalFee.TabIndex = 20;
            this.lblTotalFee.Text = "Toplam Ücret";
            // 
            // txtTotalFee
            // 
            this.txtTotalFee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.txtTotalFee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalFee.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTotalFee.Location = new System.Drawing.Point(390, 218);
            this.txtTotalFee.Name = "txtTotalFee";
            this.txtTotalFee.ReadOnly = true;
            this.txtTotalFee.Size = new System.Drawing.Size(110, 26);
            this.txtTotalFee.TabIndex = 21;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNote.Location = new System.Drawing.Point(20, 256);
            this.lblNote.Name = "lblNote";
            this.lblNote.TabIndex = 22;
            this.lblNote.Text = "Not";
            // 
            // txtNote
            // 
            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtNote.Location = new System.Drawing.Point(20, 278);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(480, 110);
            this.txtNote.TabIndex = 23;
            // 
            // pnlGapSummary
            // 
            this.pnlGapSummary.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapSummary.Location = new System.Drawing.Point(550, 20);
            this.pnlGapSummary.Name = "pnlGapSummary";
            this.pnlGapSummary.Size = new System.Drawing.Size(20, 416);
            this.pnlGapSummary.TabIndex = 1;
            // 
            // pnlSummaryCard
            // 
            this.pnlSummaryCard.Controls.Add(this.lblSummaryCaption);
            this.pnlSummaryCard.Controls.Add(this.lblSumField);
            this.pnlSummaryCard.Controls.Add(this.lblSumFieldType);
            this.pnlSummaryCard.Controls.Add(this.pnlSumLine1);
            this.pnlSummaryCard.Controls.Add(this.lblSumDate);
            this.pnlSummaryCard.Controls.Add(this.lblSumTime);
            this.pnlSummaryCard.Controls.Add(this.lblSumDuration);
            this.pnlSummaryCard.Controls.Add(this.pnlSumLine2);
            this.pnlSummaryCard.Controls.Add(this.lblSumFeeCaption);
            this.pnlSummaryCard.Controls.Add(this.lblSumFee);
            this.pnlSummaryCard.Controls.Add(this.lblSumPayment);
            this.pnlSummaryCard.Controls.Add(this.lblSumAvailability);
            this.pnlSummaryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSummaryCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSummaryCard.Location = new System.Drawing.Point(570, 20);
            this.pnlSummaryCard.Name = "pnlSummaryCard";
            this.pnlSummaryCard.Size = new System.Drawing.Size(270, 416);
            this.pnlSummaryCard.TabIndex = 2;
            this.pnlSummaryCard.Tag = "card";
            // 
            // lblSummaryCaption
            // 
            this.lblSummaryCaption.AutoSize = true;
            this.lblSummaryCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSummaryCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSummaryCaption.Location = new System.Drawing.Point(20, 18);
            this.lblSummaryCaption.Name = "lblSummaryCaption";
            this.lblSummaryCaption.TabIndex = 0;
            this.lblSummaryCaption.Text = "REZERVASYON ÖZETİ";
            // 
            // lblSumField
            // 
            this.lblSumField.AutoSize = true;
            this.lblSumField.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumField.ForeColor = System.Drawing.Color.White;
            this.lblSumField.Location = new System.Drawing.Point(18, 42);
            this.lblSumField.Name = "lblSumField";
            this.lblSumField.TabIndex = 1;
            this.lblSumField.Text = "SAHA 1";
            // 
            // lblSumFieldType
            // 
            this.lblSumFieldType.AutoSize = true;
            this.lblSumFieldType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumFieldType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSumFieldType.Location = new System.Drawing.Point(21, 80);
            this.lblSumFieldType.Name = "lblSumFieldType";
            this.lblSumFieldType.TabIndex = 2;
            this.lblSumFieldType.Text = "7+1 Kişilik";
            // 
            // pnlSumLine1
            // 
            this.pnlSumLine1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlSumLine1.Location = new System.Drawing.Point(20, 108);
            this.pnlSumLine1.Name = "pnlSumLine1";
            this.pnlSumLine1.Size = new System.Drawing.Size(230, 1);
            this.pnlSumLine1.TabIndex = 3;
            // 
            // lblSumDate
            // 
            this.lblSumDate.AutoSize = true;
            this.lblSumDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumDate.ForeColor = System.Drawing.Color.White;
            this.lblSumDate.Location = new System.Drawing.Point(20, 120);
            this.lblSumDate.Name = "lblSumDate";
            this.lblSumDate.TabIndex = 4;
            this.lblSumDate.Text = "-";
            // 
            // lblSumTime
            // 
            this.lblSumTime.AutoSize = true;
            this.lblSumTime.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumTime.ForeColor = System.Drawing.Color.White;
            this.lblSumTime.Location = new System.Drawing.Point(18, 146);
            this.lblSumTime.Name = "lblSumTime";
            this.lblSumTime.TabIndex = 5;
            this.lblSumTime.Text = "19:00 - 20:00";
            // 
            // lblSumDuration
            // 
            this.lblSumDuration.AutoSize = true;
            this.lblSumDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumDuration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSumDuration.Location = new System.Drawing.Point(21, 178);
            this.lblSumDuration.Name = "lblSumDuration";
            this.lblSumDuration.TabIndex = 6;
            this.lblSumDuration.Text = "1 Saat";
            // 
            // pnlSumLine2
            // 
            this.pnlSumLine2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlSumLine2.Location = new System.Drawing.Point(20, 208);
            this.pnlSumLine2.Name = "pnlSumLine2";
            this.pnlSumLine2.Size = new System.Drawing.Size(230, 1);
            this.pnlSumLine2.TabIndex = 7;
            // 
            // lblSumFeeCaption
            // 
            this.lblSumFeeCaption.AutoSize = true;
            this.lblSumFeeCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumFeeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSumFeeCaption.Location = new System.Drawing.Point(20, 220);
            this.lblSumFeeCaption.Name = "lblSumFeeCaption";
            this.lblSumFeeCaption.TabIndex = 8;
            this.lblSumFeeCaption.Text = "ÜCRET";
            // 
            // lblSumFee
            // 
            this.lblSumFee.AutoSize = true;
            this.lblSumFee.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(222)))), ((int)(((byte)(128)))));
            this.lblSumFee.Location = new System.Drawing.Point(16, 240);
            this.lblSumFee.Name = "lblSumFee";
            this.lblSumFee.TabIndex = 9;
            this.lblSumFee.Text = "₺750";
            // 
            // lblSumPayment
            // 
            this.lblSumPayment.AutoSize = false;
            this.lblSumPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblSumPayment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblSumPayment.Location = new System.Drawing.Point(20, 296);
            this.lblSumPayment.Name = "lblSumPayment";
            this.lblSumPayment.Size = new System.Drawing.Size(110, 26);
            this.lblSumPayment.TabIndex = 10;
            this.lblSumPayment.Tag = "badge";
            this.lblSumPayment.Text = "Ödenmedi";
            this.lblSumPayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSumAvailability
            // 
            this.lblSumAvailability.AutoSize = false;
            this.lblSumAvailability.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSumAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(222)))), ((int)(((byte)(128)))));
            this.lblSumAvailability.Location = new System.Drawing.Point(20, 336);
            this.lblSumAvailability.Name = "lblSumAvailability";
            this.lblSumAvailability.Size = new System.Drawing.Size(230, 60);
            this.lblSumAvailability.TabIndex = 11;
            this.lblSumAvailability.Text = "";
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.pnlFooterLine);
            this.pnlFooter.Controls.Add(this.lblFooterHint);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(860, 72);
            this.pnlFooter.TabIndex = 1;
            // 
            // pnlFooterLine
            // 
            this.pnlFooterLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlFooterLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterLine.Location = new System.Drawing.Point(0, 0);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(860, 1);
            this.pnlFooterLine.TabIndex = 0;
            // 
            // lblFooterHint
            // 
            this.lblFooterHint.AutoSize = true;
            this.lblFooterHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFooterHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFooterHint.Location = new System.Drawing.Point(24, 28);
            this.lblFooterHint.Name = "lblFooterHint";
            this.lblFooterHint.TabIndex = 1;
            this.lblFooterHint.Text = "* ile işaretli alanlar zorunludur.";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCancel.Location = new System.Drawing.Point(480, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(600, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(236, 42);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "✔  Rezervasyonu Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeaderIcon);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(860, 72);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblHeaderIcon
            // 
            this.lblHeaderIcon.AutoSize = false;
            this.lblHeaderIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblHeaderIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderIcon.ForeColor = System.Drawing.Color.White;
            this.lblHeaderIcon.Location = new System.Drawing.Point(24, 16);
            this.lblHeaderIcon.Name = "lblHeaderIcon";
            this.lblHeaderIcon.Size = new System.Drawing.Size(40, 40);
            this.lblHeaderIcon.TabIndex = 0;
            this.lblHeaderIcon.Tag = "card";
            this.lblHeaderIcon.Text = "📅";
            this.lblHeaderIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(76, 13);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.TabIndex = 1;
            this.lblHeaderTitle.Text = "Yeni Rezervasyon";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(78, 42);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "Bilgileri doldurun, özet sağ tarafta otomatik güncellenir.";
            // 
            // FrmAddReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(860, 600);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.CancelButton = this.btnCancel;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddReservation";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Rezervasyon";
            this.Load += new System.EventHandler(this.FrmAddReservation_Load);
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHourlyFee)).EndInit();
            this.pnlGapSummary.ResumeLayout(false);
            this.pnlGapSummary.PerformLayout();
            this.pnlSummaryCard.ResumeLayout(false);
            this.pnlSummaryCard.PerformLayout();
            this.pnlSumLine1.ResumeLayout(false);
            this.pnlSumLine1.PerformLayout();
            this.pnlSumLine2.ResumeLayout(false);
            this.pnlSumLine2.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlFooterLine.ResumeLayout(false);
            this.pnlFooterLine.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox mtbPhone;
        private System.Windows.Forms.Label lblTeam;
        private System.Windows.Forms.ComboBox cmbTeam;
        private System.Windows.Forms.Label lblField;
        private System.Windows.Forms.ComboBox cmbField;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.ComboBox cmbStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.ComboBox cmbEndTime;
        private System.Windows.Forms.Label lblHourlyFee;
        private System.Windows.Forms.NumericUpDown numHourlyFee;
        private System.Windows.Forms.Label lblTotalFee;
        private System.Windows.Forms.TextBox txtTotalFee;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlGapSummary;
        private System.Windows.Forms.Panel pnlSummaryCard;
        private System.Windows.Forms.Label lblSummaryCaption;
        private System.Windows.Forms.Label lblSumField;
        private System.Windows.Forms.Label lblSumFieldType;
        private System.Windows.Forms.Panel pnlSumLine1;
        private System.Windows.Forms.Label lblSumDate;
        private System.Windows.Forms.Label lblSumTime;
        private System.Windows.Forms.Label lblSumDuration;
        private System.Windows.Forms.Panel pnlSumLine2;
        private System.Windows.Forms.Label lblSumFeeCaption;
        private System.Windows.Forms.Label lblSumFee;
        private System.Windows.Forms.Label lblSumPayment;
        private System.Windows.Forms.Label lblSumAvailability;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlFooterLine;
        private System.Windows.Forms.Label lblFooterHint;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderIcon;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
    }
}
