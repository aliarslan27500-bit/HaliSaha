namespace HaliSahaYonetim.Forms
{
    partial class FrmPayments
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
            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colTransactionNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReservation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblPaymentCount = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTodayPayment = new System.Windows.Forms.Panel();
            this.lblTodayPaymentIcon = new System.Windows.Forms.Label();
            this.lblTodayPaymentTitle = new System.Windows.Forms.Label();
            this.lblTodayPaymentValue = new System.Windows.Forms.Label();
            this.lblTodayPaymentDesc = new System.Windows.Forms.Label();
            this.pnlPendingPayment = new System.Windows.Forms.Panel();
            this.lblPendingPaymentIcon = new System.Windows.Forms.Label();
            this.lblPendingPaymentTitle = new System.Windows.Forms.Label();
            this.lblPendingPaymentValue = new System.Windows.Forms.Label();
            this.lblPendingPaymentDesc = new System.Windows.Forms.Label();
            this.pnlMonthlyIncome = new System.Windows.Forms.Panel();
            this.lblMonthlyIncomeIcon = new System.Windows.Forms.Label();
            this.lblMonthlyIncomeTitle = new System.Windows.Forms.Label();
            this.lblMonthlyIncomeValue = new System.Windows.Forms.Label();
            this.lblMonthlyIncomeDesc = new System.Windows.Forms.Label();
            this.pnlTransactionCount = new System.Windows.Forms.Panel();
            this.lblTransactionCountIcon = new System.Windows.Forms.Label();
            this.lblTransactionCountTitle = new System.Windows.Forms.Label();
            this.lblTransactionCountValue = new System.Windows.Forms.Label();
            this.lblTransactionCountDesc = new System.Windows.Forms.Label();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.pnlGap2.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlGap1.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTodayPayment.SuspendLayout();
            this.pnlPendingPayment.SuspendLayout();
            this.pnlMonthlyIncome.SuspendLayout();
            this.pnlTransactionCount.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.Controls.Add(this.dgvPayments);
            this.pnlGridCard.Controls.Add(this.lblGridTitle);
            this.pnlGridCard.BackColor = System.Drawing.Color.White;
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Location = new System.Drawing.Point(0, 204);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.pnlGridCard.Size = new System.Drawing.Size(1000, 412);
            this.pnlGridCard.TabIndex = 0;
            this.pnlGridCard.Tag = "card";
            // 
            // dgvPayments
            // 
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTransactionNo,
            this.colDate,
            this.colCustomer,
            this.colReservation,
            this.colAmount,
            this.colMethod,
            this.colStatus,
            this.colAction});
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.AllowUserToResizeRows = false;
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPayments.ColumnHeadersHeight = 42;
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.Location = new System.Drawing.Point(16, 44);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.RowTemplate.Height = 42;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(968, 356);
            this.dgvPayments.TabIndex = 0;
            this.dgvPayments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPayments_CellClick);
            // 
            // colTransactionNo
            // 
            this.colTransactionNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTransactionNo.FillWeight = 120F;
            this.colTransactionNo.HeaderText = "İŞLEM NO";
            this.colTransactionNo.MinimumWidth = 120;
            this.colTransactionNo.Name = "colTransactionNo";
            this.colTransactionNo.ReadOnly = true;
            this.colTransactionNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colDate
            // 
            this.colDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDate.FillWeight = 115F;
            this.colDate.HeaderText = "TARİH";
            this.colDate.MinimumWidth = 115;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colCustomer
            // 
            this.colCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCustomer.FillWeight = 130F;
            this.colCustomer.HeaderText = "MÜŞTERİ";
            this.colCustomer.MinimumWidth = 110;
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            this.colCustomer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colReservation
            // 
            this.colReservation.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReservation.FillWeight = 130F;
            this.colReservation.HeaderText = "REZERVASYON";
            this.colReservation.MinimumWidth = 130;
            this.colReservation.Name = "colReservation";
            this.colReservation.ReadOnly = true;
            this.colReservation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colAmount
            // 
            this.colAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colAmount.FillWeight = 80F;
            this.colAmount.HeaderText = "TUTAR";
            this.colAmount.MinimumWidth = 80;
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colMethod
            // 
            this.colMethod.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMethod.FillWeight = 110F;
            this.colMethod.HeaderText = "ÖDEME YÖNTEMİ";
            this.colMethod.MinimumWidth = 110;
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            this.colMethod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colStatus
            // 
            this.colStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colStatus.FillWeight = 120F;
            this.colStatus.HeaderText = "DURUM";
            this.colStatus.MinimumWidth = 120;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colAction
            // 
            this.colAction.HeaderText = "";
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colAction.Width = 96;
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = false;
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblGridTitle.Location = new System.Drawing.Point(0, 0);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(300, 36);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Text = "Ödeme Hareketleri";
            this.lblGridTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 189);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap2.TabIndex = 1;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblSearchIcon);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.cmbMethod);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Controls.Add(this.lblPaymentCount);
            this.pnlFilter.Controls.Add(this.btnExport);
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 125);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1000, 64);
            this.pnlFilter.TabIndex = 2;
            this.pnlFilter.Tag = "card";
            // 
            // lblSearchIcon
            // 
            this.lblSearchIcon.AutoSize = true;
            this.lblSearchIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSearchIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSearchIcon.Location = new System.Drawing.Point(20, 19);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.TabIndex = 0;
            this.lblSearchIcon.Text = "🔍";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSearch.Location = new System.Drawing.Point(50, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 26);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Location = new System.Drawing.Point(310, 18);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(150, 27);
            this.cmbMethod.TabIndex = 2;
            this.cmbMethod.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(474, 18);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(160, 27);
            this.cmbStatus.TabIndex = 3;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblPaymentCount
            // 
            this.lblPaymentCount.AutoSize = true;
            this.lblPaymentCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaymentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPaymentCount.Location = new System.Drawing.Point(650, 22);
            this.lblPaymentCount.Name = "lblPaymentCount";
            this.lblPaymentCount.TabIndex = 4;
            this.lblPaymentCount.Text = "0 işlem";
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(820, 13);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(160, 38);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "⬇  Dışa Aktar (CSV)";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 110);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap1.TabIndex = 3;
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
            this.tlpStats.Controls.Add(this.pnlTodayPayment, 0, 0);
            this.tlpStats.Controls.Add(this.pnlPendingPayment, 1, 0);
            this.tlpStats.Controls.Add(this.pnlMonthlyIncome, 2, 0);
            this.tlpStats.Controls.Add(this.pnlTransactionCount, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.Size = new System.Drawing.Size(1000, 110);
            this.tlpStats.TabIndex = 4;
            // 
            // pnlTodayPayment
            // 
            this.pnlTodayPayment.Controls.Add(this.lblTodayPaymentIcon);
            this.pnlTodayPayment.Controls.Add(this.lblTodayPaymentTitle);
            this.pnlTodayPayment.Controls.Add(this.lblTodayPaymentValue);
            this.pnlTodayPayment.Controls.Add(this.lblTodayPaymentDesc);
            this.pnlTodayPayment.BackColor = System.Drawing.Color.White;
            this.pnlTodayPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTodayPayment.Location = new System.Drawing.Point(0, 0);
            this.pnlTodayPayment.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlTodayPayment.Name = "pnlTodayPayment";
            this.pnlTodayPayment.Size = new System.Drawing.Size(235, 110);
            this.pnlTodayPayment.TabIndex = 0;
            this.pnlTodayPayment.Tag = "card";
            // 
            // lblTodayPaymentIcon
            // 
            this.lblTodayPaymentIcon.AutoSize = false;
            this.lblTodayPaymentIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblTodayPaymentIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayPaymentIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblTodayPaymentIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTodayPaymentIcon.Name = "lblTodayPaymentIcon";
            this.lblTodayPaymentIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTodayPaymentIcon.TabIndex = 0;
            this.lblTodayPaymentIcon.Tag = "card";
            this.lblTodayPaymentIcon.Text = "💳";
            this.lblTodayPaymentIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodayPaymentTitle
            // 
            this.lblTodayPaymentTitle.AutoSize = true;
            this.lblTodayPaymentTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayPaymentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayPaymentTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTodayPaymentTitle.Name = "lblTodayPaymentTitle";
            this.lblTodayPaymentTitle.TabIndex = 1;
            this.lblTodayPaymentTitle.Text = "BUGÜNKÜ ÖDEME";
            // 
            // lblTodayPaymentValue
            // 
            this.lblTodayPaymentValue.AutoSize = true;
            this.lblTodayPaymentValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayPaymentValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTodayPaymentValue.Location = new System.Drawing.Point(76, 38);
            this.lblTodayPaymentValue.Name = "lblTodayPaymentValue";
            this.lblTodayPaymentValue.TabIndex = 2;
            this.lblTodayPaymentValue.Text = "₺0";
            // 
            // lblTodayPaymentDesc
            // 
            this.lblTodayPaymentDesc.AutoSize = true;
            this.lblTodayPaymentDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTodayPaymentDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTodayPaymentDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTodayPaymentDesc.Name = "lblTodayPaymentDesc";
            this.lblTodayPaymentDesc.TabIndex = 3;
            this.lblTodayPaymentDesc.Text = "Bugün tahsil edilen";
            // 
            // pnlPendingPayment
            // 
            this.pnlPendingPayment.Controls.Add(this.lblPendingPaymentIcon);
            this.pnlPendingPayment.Controls.Add(this.lblPendingPaymentTitle);
            this.pnlPendingPayment.Controls.Add(this.lblPendingPaymentValue);
            this.pnlPendingPayment.Controls.Add(this.lblPendingPaymentDesc);
            this.pnlPendingPayment.BackColor = System.Drawing.Color.White;
            this.pnlPendingPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPendingPayment.Location = new System.Drawing.Point(0, 0);
            this.pnlPendingPayment.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlPendingPayment.Name = "pnlPendingPayment";
            this.pnlPendingPayment.Size = new System.Drawing.Size(235, 110);
            this.pnlPendingPayment.TabIndex = 1;
            this.pnlPendingPayment.Tag = "card";
            // 
            // lblPendingPaymentIcon
            // 
            this.lblPendingPaymentIcon.AutoSize = false;
            this.lblPendingPaymentIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblPendingPaymentIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingPaymentIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblPendingPaymentIcon.Location = new System.Drawing.Point(18, 18);
            this.lblPendingPaymentIcon.Name = "lblPendingPaymentIcon";
            this.lblPendingPaymentIcon.Size = new System.Drawing.Size(48, 48);
            this.lblPendingPaymentIcon.TabIndex = 0;
            this.lblPendingPaymentIcon.Tag = "card";
            this.lblPendingPaymentIcon.Text = "⏳";
            this.lblPendingPaymentIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPendingPaymentTitle
            // 
            this.lblPendingPaymentTitle.AutoSize = true;
            this.lblPendingPaymentTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingPaymentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPendingPaymentTitle.Location = new System.Drawing.Point(78, 20);
            this.lblPendingPaymentTitle.Name = "lblPendingPaymentTitle";
            this.lblPendingPaymentTitle.TabIndex = 1;
            this.lblPendingPaymentTitle.Text = "BEKLEYEN ÖDEME";
            // 
            // lblPendingPaymentValue
            // 
            this.lblPendingPaymentValue.AutoSize = true;
            this.lblPendingPaymentValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingPaymentValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingPaymentValue.Location = new System.Drawing.Point(76, 38);
            this.lblPendingPaymentValue.Name = "lblPendingPaymentValue";
            this.lblPendingPaymentValue.TabIndex = 2;
            this.lblPendingPaymentValue.Text = "₺0";
            // 
            // lblPendingPaymentDesc
            // 
            this.lblPendingPaymentDesc.AutoSize = true;
            this.lblPendingPaymentDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingPaymentDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPendingPaymentDesc.Location = new System.Drawing.Point(19, 80);
            this.lblPendingPaymentDesc.Name = "lblPendingPaymentDesc";
            this.lblPendingPaymentDesc.TabIndex = 3;
            this.lblPendingPaymentDesc.Text = "Tahsil edilmeyi bekliyor";
            // 
            // pnlMonthlyIncome
            // 
            this.pnlMonthlyIncome.Controls.Add(this.lblMonthlyIncomeIcon);
            this.pnlMonthlyIncome.Controls.Add(this.lblMonthlyIncomeTitle);
            this.pnlMonthlyIncome.Controls.Add(this.lblMonthlyIncomeValue);
            this.pnlMonthlyIncome.Controls.Add(this.lblMonthlyIncomeDesc);
            this.pnlMonthlyIncome.BackColor = System.Drawing.Color.White;
            this.pnlMonthlyIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMonthlyIncome.Location = new System.Drawing.Point(0, 0);
            this.pnlMonthlyIncome.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlMonthlyIncome.Name = "pnlMonthlyIncome";
            this.pnlMonthlyIncome.Size = new System.Drawing.Size(235, 110);
            this.pnlMonthlyIncome.TabIndex = 2;
            this.pnlMonthlyIncome.Tag = "card";
            // 
            // lblMonthlyIncomeIcon
            // 
            this.lblMonthlyIncomeIcon.AutoSize = false;
            this.lblMonthlyIncomeIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblMonthlyIncomeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMonthlyIncomeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblMonthlyIncomeIcon.Location = new System.Drawing.Point(18, 18);
            this.lblMonthlyIncomeIcon.Name = "lblMonthlyIncomeIcon";
            this.lblMonthlyIncomeIcon.Size = new System.Drawing.Size(48, 48);
            this.lblMonthlyIncomeIcon.TabIndex = 0;
            this.lblMonthlyIncomeIcon.Tag = "card";
            this.lblMonthlyIncomeIcon.Text = "📈";
            this.lblMonthlyIncomeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMonthlyIncomeTitle
            // 
            this.lblMonthlyIncomeTitle.AutoSize = true;
            this.lblMonthlyIncomeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMonthlyIncomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMonthlyIncomeTitle.Location = new System.Drawing.Point(78, 20);
            this.lblMonthlyIncomeTitle.Name = "lblMonthlyIncomeTitle";
            this.lblMonthlyIncomeTitle.TabIndex = 1;
            this.lblMonthlyIncomeTitle.Text = "AYLIK GELİR";
            // 
            // lblMonthlyIncomeValue
            // 
            this.lblMonthlyIncomeValue.AutoSize = true;
            this.lblMonthlyIncomeValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMonthlyIncomeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMonthlyIncomeValue.Location = new System.Drawing.Point(76, 38);
            this.lblMonthlyIncomeValue.Name = "lblMonthlyIncomeValue";
            this.lblMonthlyIncomeValue.TabIndex = 2;
            this.lblMonthlyIncomeValue.Text = "₺0";
            // 
            // lblMonthlyIncomeDesc
            // 
            this.lblMonthlyIncomeDesc.AutoSize = true;
            this.lblMonthlyIncomeDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMonthlyIncomeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMonthlyIncomeDesc.Location = new System.Drawing.Point(19, 80);
            this.lblMonthlyIncomeDesc.Name = "lblMonthlyIncomeDesc";
            this.lblMonthlyIncomeDesc.TabIndex = 3;
            this.lblMonthlyIncomeDesc.Text = "Bu ay tahsil edilen";
            // 
            // pnlTransactionCount
            // 
            this.pnlTransactionCount.Controls.Add(this.lblTransactionCountIcon);
            this.pnlTransactionCount.Controls.Add(this.lblTransactionCountTitle);
            this.pnlTransactionCount.Controls.Add(this.lblTransactionCountValue);
            this.pnlTransactionCount.Controls.Add(this.lblTransactionCountDesc);
            this.pnlTransactionCount.BackColor = System.Drawing.Color.White;
            this.pnlTransactionCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTransactionCount.Location = new System.Drawing.Point(0, 0);
            this.pnlTransactionCount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTransactionCount.Name = "pnlTransactionCount";
            this.pnlTransactionCount.Size = new System.Drawing.Size(235, 110);
            this.pnlTransactionCount.TabIndex = 3;
            this.pnlTransactionCount.Tag = "card";
            // 
            // lblTransactionCountIcon
            // 
            this.lblTransactionCountIcon.AutoSize = false;
            this.lblTransactionCountIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.lblTransactionCountIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransactionCountIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(51)))), ((int)(((byte)(234)))));
            this.lblTransactionCountIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTransactionCountIcon.Name = "lblTransactionCountIcon";
            this.lblTransactionCountIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTransactionCountIcon.TabIndex = 0;
            this.lblTransactionCountIcon.Tag = "card";
            this.lblTransactionCountIcon.Text = "🧾";
            this.lblTransactionCountIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTransactionCountTitle
            // 
            this.lblTransactionCountTitle.AutoSize = true;
            this.lblTransactionCountTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransactionCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTransactionCountTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTransactionCountTitle.Name = "lblTransactionCountTitle";
            this.lblTransactionCountTitle.TabIndex = 1;
            this.lblTransactionCountTitle.Text = "İŞLEM SAYISI";
            // 
            // lblTransactionCountValue
            // 
            this.lblTransactionCountValue.AutoSize = true;
            this.lblTransactionCountValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransactionCountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTransactionCountValue.Location = new System.Drawing.Point(76, 38);
            this.lblTransactionCountValue.Name = "lblTransactionCountValue";
            this.lblTransactionCountValue.TabIndex = 2;
            this.lblTransactionCountValue.Text = "0";
            // 
            // lblTransactionCountDesc
            // 
            this.lblTransactionCountDesc.AutoSize = true;
            this.lblTransactionCountDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransactionCountDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTransactionCountDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTransactionCountDesc.Name = "lblTransactionCountDesc";
            this.lblTransactionCountDesc.TabIndex = 3;
            this.lblTransactionCountDesc.Text = "Bu ayki ödeme hareketi";
            // 
            // FrmPayments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.tlpStats);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPayments";
            this.ShowInTaskbar = false;
            this.Text = "Ödemeler";
            this.Load += new System.EventHandler(this.FrmPayments_Load);
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.pnlGap2.ResumeLayout(false);
            this.pnlGap2.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlGap1.ResumeLayout(false);
            this.pnlGap1.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.tlpStats.PerformLayout();
            this.pnlTodayPayment.ResumeLayout(false);
            this.pnlTodayPayment.PerformLayout();
            this.pnlPendingPayment.ResumeLayout(false);
            this.pnlPendingPayment.PerformLayout();
            this.pnlMonthlyIncome.ResumeLayout(false);
            this.pnlMonthlyIncome.PerformLayout();
            this.pnlTransactionCount.ResumeLayout(false);
            this.pnlTransactionCount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransactionNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReservation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblPaymentCount;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTodayPayment;
        private System.Windows.Forms.Label lblTodayPaymentIcon;
        private System.Windows.Forms.Label lblTodayPaymentTitle;
        private System.Windows.Forms.Label lblTodayPaymentValue;
        private System.Windows.Forms.Label lblTodayPaymentDesc;
        private System.Windows.Forms.Panel pnlPendingPayment;
        private System.Windows.Forms.Label lblPendingPaymentIcon;
        private System.Windows.Forms.Label lblPendingPaymentTitle;
        private System.Windows.Forms.Label lblPendingPaymentValue;
        private System.Windows.Forms.Label lblPendingPaymentDesc;
        private System.Windows.Forms.Panel pnlMonthlyIncome;
        private System.Windows.Forms.Label lblMonthlyIncomeIcon;
        private System.Windows.Forms.Label lblMonthlyIncomeTitle;
        private System.Windows.Forms.Label lblMonthlyIncomeValue;
        private System.Windows.Forms.Label lblMonthlyIncomeDesc;
        private System.Windows.Forms.Panel pnlTransactionCount;
        private System.Windows.Forms.Label lblTransactionCountIcon;
        private System.Windows.Forms.Label lblTransactionCountTitle;
        private System.Windows.Forms.Label lblTransactionCountValue;
        private System.Windows.Forms.Label lblTransactionCountDesc;
    }
}
