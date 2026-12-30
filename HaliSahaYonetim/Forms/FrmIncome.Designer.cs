namespace HaliSahaYonetim.Forms
{
    partial class FrmIncome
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
            this.pnlIncomeChartCard = new System.Windows.Forms.Panel();
            this.pnlIncomeCanvas = new System.Windows.Forms.Panel();
            this.lblIncomeChartTitle = new System.Windows.Forms.Label();
            this.pnlGapRight = new System.Windows.Forms.Panel();
            this.pnlIncomeTableCard = new System.Windows.Forms.Panel();
            this.dgvIncome = new System.Windows.Forms.DataGridView();
            this.colPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblIncomeTableTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalIncome = new System.Windows.Forms.Panel();
            this.lblTotalIncomeIcon = new System.Windows.Forms.Label();
            this.lblTotalIncomeTitle = new System.Windows.Forms.Label();
            this.lblTotalIncomeValue = new System.Windows.Forms.Label();
            this.lblTotalIncomeDesc = new System.Windows.Forms.Label();
            this.pnlPaid = new System.Windows.Forms.Panel();
            this.lblPaidIcon = new System.Windows.Forms.Label();
            this.lblPaidTitle = new System.Windows.Forms.Label();
            this.lblPaidValue = new System.Windows.Forms.Label();
            this.lblPaidDesc = new System.Windows.Forms.Label();
            this.pnlPending = new System.Windows.Forms.Panel();
            this.lblPendingIcon = new System.Windows.Forms.Label();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.lblPendingValue = new System.Windows.Forms.Label();
            this.lblPendingDesc = new System.Windows.Forms.Label();
            this.pnlCancelled = new System.Windows.Forms.Panel();
            this.lblCancelledIcon = new System.Windows.Forms.Label();
            this.lblCancelledTitle = new System.Windows.Forms.Label();
            this.lblCancelledValue = new System.Windows.Forms.Label();
            this.lblCancelledDesc = new System.Windows.Forms.Label();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.pnlPeriod = new System.Windows.Forms.Panel();
            this.rbDaily = new System.Windows.Forms.RadioButton();
            this.rbWeekly = new System.Windows.Forms.RadioButton();
            this.rbMonthly = new System.Windows.Forms.RadioButton();
            this.rbYearly = new System.Windows.Forms.RadioButton();
            this.lblPeriodRange = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBottom.SuspendLayout();
            this.pnlIncomeChartCard.SuspendLayout();
            this.pnlIncomeCanvas.SuspendLayout();
            this.pnlGapRight.SuspendLayout();
            this.pnlIncomeTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).BeginInit();
            this.pnlGap2.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalIncome.SuspendLayout();
            this.pnlPaid.SuspendLayout();
            this.pnlPending.SuspendLayout();
            this.pnlCancelled.SuspendLayout();
            this.pnlGap1.SuspendLayout();
            this.pnlPeriod.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.pnlIncomeChartCard);
            this.pnlBottom.Controls.Add(this.pnlGapRight);
            this.pnlBottom.Controls.Add(this.pnlIncomeTableCard);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(0, 204);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1000, 412);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlIncomeChartCard
            // 
            this.pnlIncomeChartCard.Controls.Add(this.pnlIncomeCanvas);
            this.pnlIncomeChartCard.Controls.Add(this.lblIncomeChartTitle);
            this.pnlIncomeChartCard.BackColor = System.Drawing.Color.White;
            this.pnlIncomeChartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIncomeChartCard.Location = new System.Drawing.Point(0, 0);
            this.pnlIncomeChartCard.Name = "pnlIncomeChartCard";
            this.pnlIncomeChartCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlIncomeChartCard.Size = new System.Drawing.Size(585, 412);
            this.pnlIncomeChartCard.TabIndex = 0;
            this.pnlIncomeChartCard.Tag = "card";
            // 
            // pnlIncomeCanvas
            // 
            this.pnlIncomeCanvas.BackColor = System.Drawing.Color.White;
            this.pnlIncomeCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIncomeCanvas.Location = new System.Drawing.Point(14, 42);
            this.pnlIncomeCanvas.Name = "pnlIncomeCanvas";
            this.pnlIncomeCanvas.Size = new System.Drawing.Size(557, 360);
            this.pnlIncomeCanvas.TabIndex = 0;
            this.pnlIncomeCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlIncomeCanvas_Paint);
            this.pnlIncomeCanvas.Resize += new System.EventHandler(this.pnlIncomeCanvas_Resize);
            // 
            // lblIncomeChartTitle
            // 
            this.lblIncomeChartTitle.AutoSize = false;
            this.lblIncomeChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIncomeChartTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIncomeChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblIncomeChartTitle.Location = new System.Drawing.Point(0, 0);
            this.lblIncomeChartTitle.Name = "lblIncomeChartTitle";
            this.lblIncomeChartTitle.Size = new System.Drawing.Size(300, 32);
            this.lblIncomeChartTitle.TabIndex = 1;
            this.lblIncomeChartTitle.Text = "↗  Gelir Grafiği";
            this.lblIncomeChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGapRight
            // 
            this.pnlGapRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapRight.Location = new System.Drawing.Point(585, 0);
            this.pnlGapRight.Name = "pnlGapRight";
            this.pnlGapRight.Size = new System.Drawing.Size(15, 412);
            this.pnlGapRight.TabIndex = 1;
            // 
            // pnlIncomeTableCard
            // 
            this.pnlIncomeTableCard.Controls.Add(this.dgvIncome);
            this.pnlIncomeTableCard.Controls.Add(this.lblIncomeTableTitle);
            this.pnlIncomeTableCard.BackColor = System.Drawing.Color.White;
            this.pnlIncomeTableCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlIncomeTableCard.Location = new System.Drawing.Point(600, 0);
            this.pnlIncomeTableCard.Name = "pnlIncomeTableCard";
            this.pnlIncomeTableCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlIncomeTableCard.Size = new System.Drawing.Size(400, 412);
            this.pnlIncomeTableCard.TabIndex = 2;
            this.pnlIncomeTableCard.Tag = "card";
            // 
            // dgvIncome
            // 
            this.dgvIncome.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPeriod,
            this.colCount,
            this.colPaid,
            this.colPendingAmount,
            this.colCancelled});
            this.dgvIncome.AllowUserToAddRows = false;
            this.dgvIncome.AllowUserToDeleteRows = false;
            this.dgvIncome.AllowUserToResizeRows = false;
            this.dgvIncome.BackgroundColor = System.Drawing.Color.White;
            this.dgvIncome.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvIncome.ColumnHeadersHeight = 42;
            this.dgvIncome.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIncome.Location = new System.Drawing.Point(14, 42);
            this.dgvIncome.MultiSelect = false;
            this.dgvIncome.Name = "dgvIncome";
            this.dgvIncome.ReadOnly = true;
            this.dgvIncome.RowHeadersVisible = false;
            this.dgvIncome.RowTemplate.Height = 38;
            this.dgvIncome.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIncome.Size = new System.Drawing.Size(372, 360);
            this.dgvIncome.TabIndex = 0;
            // 
            // colPeriod
            // 
            this.colPeriod.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPeriod.FillWeight = 110F;
            this.colPeriod.HeaderText = "DÖNEM";
            this.colPeriod.MinimumWidth = 80;
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.ReadOnly = true;
            this.colPeriod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colCount
            // 
            this.colCount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCount.FillWeight = 45F;
            this.colCount.HeaderText = "REZ.";
            this.colCount.MinimumWidth = 45;
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            this.colCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colPaid
            // 
            this.colPaid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPaid.FillWeight = 80F;
            this.colPaid.HeaderText = "ÖDENEN";
            this.colPaid.MinimumWidth = 80;
            this.colPaid.Name = "colPaid";
            this.colPaid.ReadOnly = true;
            this.colPaid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colPendingAmount
            // 
            this.colPendingAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPendingAmount.FillWeight = 80F;
            this.colPendingAmount.HeaderText = "BEKLEYEN";
            this.colPendingAmount.MinimumWidth = 80;
            this.colPendingAmount.Name = "colPendingAmount";
            this.colPendingAmount.ReadOnly = true;
            this.colPendingAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colCancelled
            // 
            this.colCancelled.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCancelled.FillWeight = 45F;
            this.colCancelled.HeaderText = "İPTAL";
            this.colCancelled.MinimumWidth = 45;
            this.colCancelled.Name = "colCancelled";
            this.colCancelled.ReadOnly = true;
            this.colCancelled.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // lblIncomeTableTitle
            // 
            this.lblIncomeTableTitle.AutoSize = false;
            this.lblIncomeTableTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIncomeTableTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIncomeTableTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblIncomeTableTitle.Location = new System.Drawing.Point(0, 0);
            this.lblIncomeTableTitle.Name = "lblIncomeTableTitle";
            this.lblIncomeTableTitle.Size = new System.Drawing.Size(300, 32);
            this.lblIncomeTableTitle.TabIndex = 1;
            this.lblIncomeTableTitle.Text = "☰  Dönem Detayı";
            this.lblIncomeTableTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 189);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap2.TabIndex = 1;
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
            this.tlpStats.Controls.Add(this.pnlTotalIncome, 0, 0);
            this.tlpStats.Controls.Add(this.pnlPaid, 1, 0);
            this.tlpStats.Controls.Add(this.pnlPending, 2, 0);
            this.tlpStats.Controls.Add(this.pnlCancelled, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(0, 79);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.Size = new System.Drawing.Size(1000, 110);
            this.tlpStats.TabIndex = 2;
            // 
            // pnlTotalIncome
            // 
            this.pnlTotalIncome.Controls.Add(this.lblTotalIncomeIcon);
            this.pnlTotalIncome.Controls.Add(this.lblTotalIncomeTitle);
            this.pnlTotalIncome.Controls.Add(this.lblTotalIncomeValue);
            this.pnlTotalIncome.Controls.Add(this.lblTotalIncomeDesc);
            this.pnlTotalIncome.BackColor = System.Drawing.Color.White;
            this.pnlTotalIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalIncome.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalIncome.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlTotalIncome.Name = "pnlTotalIncome";
            this.pnlTotalIncome.Size = new System.Drawing.Size(235, 110);
            this.pnlTotalIncome.TabIndex = 0;
            this.pnlTotalIncome.Tag = "card";
            // 
            // lblTotalIncomeIcon
            // 
            this.lblTotalIncomeIcon.AutoSize = false;
            this.lblTotalIncomeIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblTotalIncomeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalIncomeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTotalIncomeIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTotalIncomeIcon.Name = "lblTotalIncomeIcon";
            this.lblTotalIncomeIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTotalIncomeIcon.TabIndex = 0;
            this.lblTotalIncomeIcon.Tag = "card";
            this.lblTotalIncomeIcon.Text = "💰";
            this.lblTotalIncomeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalIncomeTitle
            // 
            this.lblTotalIncomeTitle.AutoSize = true;
            this.lblTotalIncomeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalIncomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalIncomeTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTotalIncomeTitle.Name = "lblTotalIncomeTitle";
            this.lblTotalIncomeTitle.TabIndex = 1;
            this.lblTotalIncomeTitle.Text = "TOPLAM GELİR";
            // 
            // lblTotalIncomeValue
            // 
            this.lblTotalIncomeValue.AutoSize = true;
            this.lblTotalIncomeValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalIncomeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalIncomeValue.Location = new System.Drawing.Point(76, 38);
            this.lblTotalIncomeValue.Name = "lblTotalIncomeValue";
            this.lblTotalIncomeValue.TabIndex = 2;
            this.lblTotalIncomeValue.Text = "₺0";
            // 
            // lblTotalIncomeDesc
            // 
            this.lblTotalIncomeDesc.AutoSize = true;
            this.lblTotalIncomeDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalIncomeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalIncomeDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTotalIncomeDesc.Name = "lblTotalIncomeDesc";
            this.lblTotalIncomeDesc.TabIndex = 3;
            this.lblTotalIncomeDesc.Text = "İptaller hariç tüm rezervasyonlar";
            // 
            // pnlPaid
            // 
            this.pnlPaid.Controls.Add(this.lblPaidIcon);
            this.pnlPaid.Controls.Add(this.lblPaidTitle);
            this.pnlPaid.Controls.Add(this.lblPaidValue);
            this.pnlPaid.Controls.Add(this.lblPaidDesc);
            this.pnlPaid.BackColor = System.Drawing.Color.White;
            this.pnlPaid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPaid.Location = new System.Drawing.Point(0, 0);
            this.pnlPaid.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlPaid.Name = "pnlPaid";
            this.pnlPaid.Size = new System.Drawing.Size(235, 110);
            this.pnlPaid.TabIndex = 1;
            this.pnlPaid.Tag = "card";
            // 
            // lblPaidIcon
            // 
            this.lblPaidIcon.AutoSize = false;
            this.lblPaidIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblPaidIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaidIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblPaidIcon.Location = new System.Drawing.Point(18, 18);
            this.lblPaidIcon.Name = "lblPaidIcon";
            this.lblPaidIcon.Size = new System.Drawing.Size(48, 48);
            this.lblPaidIcon.TabIndex = 0;
            this.lblPaidIcon.Tag = "card";
            this.lblPaidIcon.Text = "✅";
            this.lblPaidIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPaidTitle
            // 
            this.lblPaidTitle.AutoSize = true;
            this.lblPaidTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaidTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPaidTitle.Location = new System.Drawing.Point(78, 20);
            this.lblPaidTitle.Name = "lblPaidTitle";
            this.lblPaidTitle.TabIndex = 1;
            this.lblPaidTitle.Text = "ÖDENEN";
            // 
            // lblPaidValue
            // 
            this.lblPaidValue.AutoSize = true;
            this.lblPaidValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaidValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPaidValue.Location = new System.Drawing.Point(76, 38);
            this.lblPaidValue.Name = "lblPaidValue";
            this.lblPaidValue.TabIndex = 2;
            this.lblPaidValue.Text = "₺0";
            // 
            // lblPaidDesc
            // 
            this.lblPaidDesc.AutoSize = true;
            this.lblPaidDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPaidDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPaidDesc.Location = new System.Drawing.Point(19, 80);
            this.lblPaidDesc.Name = "lblPaidDesc";
            this.lblPaidDesc.TabIndex = 3;
            this.lblPaidDesc.Text = "Tahsil edildi";
            // 
            // pnlPending
            // 
            this.pnlPending.Controls.Add(this.lblPendingIcon);
            this.pnlPending.Controls.Add(this.lblPendingTitle);
            this.pnlPending.Controls.Add(this.lblPendingValue);
            this.pnlPending.Controls.Add(this.lblPendingDesc);
            this.pnlPending.BackColor = System.Drawing.Color.White;
            this.pnlPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPending.Location = new System.Drawing.Point(0, 0);
            this.pnlPending.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlPending.Name = "pnlPending";
            this.pnlPending.Size = new System.Drawing.Size(235, 110);
            this.pnlPending.TabIndex = 2;
            this.pnlPending.Tag = "card";
            // 
            // lblPendingIcon
            // 
            this.lblPendingIcon.AutoSize = false;
            this.lblPendingIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(249)))), ((int)(((byte)(195)))));
            this.lblPendingIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblPendingIcon.Location = new System.Drawing.Point(18, 18);
            this.lblPendingIcon.Name = "lblPendingIcon";
            this.lblPendingIcon.Size = new System.Drawing.Size(48, 48);
            this.lblPendingIcon.TabIndex = 0;
            this.lblPendingIcon.Tag = "card";
            this.lblPendingIcon.Text = "⏳";
            this.lblPendingIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPendingTitle
            // 
            this.lblPendingTitle.AutoSize = true;
            this.lblPendingTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPendingTitle.Location = new System.Drawing.Point(78, 20);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.TabIndex = 1;
            this.lblPendingTitle.Text = "BEKLEYEN";
            // 
            // lblPendingValue
            // 
            this.lblPendingValue.AutoSize = true;
            this.lblPendingValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingValue.Location = new System.Drawing.Point(76, 38);
            this.lblPendingValue.Name = "lblPendingValue";
            this.lblPendingValue.TabIndex = 2;
            this.lblPendingValue.Text = "₺0";
            // 
            // lblPendingDesc
            // 
            this.lblPendingDesc.AutoSize = true;
            this.lblPendingDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPendingDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPendingDesc.Location = new System.Drawing.Point(19, 80);
            this.lblPendingDesc.Name = "lblPendingDesc";
            this.lblPendingDesc.TabIndex = 3;
            this.lblPendingDesc.Text = "Henüz ödenmedi";
            // 
            // pnlCancelled
            // 
            this.pnlCancelled.Controls.Add(this.lblCancelledIcon);
            this.pnlCancelled.Controls.Add(this.lblCancelledTitle);
            this.pnlCancelled.Controls.Add(this.lblCancelledValue);
            this.pnlCancelled.Controls.Add(this.lblCancelledDesc);
            this.pnlCancelled.BackColor = System.Drawing.Color.White;
            this.pnlCancelled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCancelled.Location = new System.Drawing.Point(0, 0);
            this.pnlCancelled.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlCancelled.Name = "pnlCancelled";
            this.pnlCancelled.Size = new System.Drawing.Size(235, 110);
            this.pnlCancelled.TabIndex = 3;
            this.pnlCancelled.Tag = "card";
            // 
            // lblCancelledIcon
            // 
            this.lblCancelledIcon.AutoSize = false;
            this.lblCancelledIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblCancelledIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCancelledIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblCancelledIcon.Location = new System.Drawing.Point(18, 18);
            this.lblCancelledIcon.Name = "lblCancelledIcon";
            this.lblCancelledIcon.Size = new System.Drawing.Size(48, 48);
            this.lblCancelledIcon.TabIndex = 0;
            this.lblCancelledIcon.Tag = "card";
            this.lblCancelledIcon.Text = "❌";
            this.lblCancelledIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCancelledTitle
            // 
            this.lblCancelledTitle.AutoSize = true;
            this.lblCancelledTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCancelledTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCancelledTitle.Location = new System.Drawing.Point(78, 20);
            this.lblCancelledTitle.Name = "lblCancelledTitle";
            this.lblCancelledTitle.TabIndex = 1;
            this.lblCancelledTitle.Text = "İPTAL EDİLEN";
            // 
            // lblCancelledValue
            // 
            this.lblCancelledValue.AutoSize = true;
            this.lblCancelledValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCancelledValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCancelledValue.Location = new System.Drawing.Point(76, 38);
            this.lblCancelledValue.Name = "lblCancelledValue";
            this.lblCancelledValue.TabIndex = 2;
            this.lblCancelledValue.Text = "0";
            // 
            // lblCancelledDesc
            // 
            this.lblCancelledDesc.AutoSize = true;
            this.lblCancelledDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCancelledDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCancelledDesc.Location = new System.Drawing.Point(19, 80);
            this.lblCancelledDesc.Name = "lblCancelledDesc";
            this.lblCancelledDesc.TabIndex = 3;
            this.lblCancelledDesc.Text = "rezervasyon";
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 64);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap1.TabIndex = 3;
            // 
            // pnlPeriod
            // 
            this.pnlPeriod.Controls.Add(this.rbDaily);
            this.pnlPeriod.Controls.Add(this.rbWeekly);
            this.pnlPeriod.Controls.Add(this.rbMonthly);
            this.pnlPeriod.Controls.Add(this.rbYearly);
            this.pnlPeriod.Controls.Add(this.lblPeriodRange);
            this.pnlPeriod.Controls.Add(this.btnExport);
            this.pnlPeriod.BackColor = System.Drawing.Color.White;
            this.pnlPeriod.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPeriod.Location = new System.Drawing.Point(0, 0);
            this.pnlPeriod.Name = "pnlPeriod";
            this.pnlPeriod.Size = new System.Drawing.Size(1000, 64);
            this.pnlPeriod.TabIndex = 4;
            this.pnlPeriod.Tag = "card";
            // 
            // rbDaily
            // 
            this.rbDaily.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbDaily.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.rbDaily.Checked = true;
            this.rbDaily.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbDaily.FlatAppearance.BorderSize = 0;
            this.rbDaily.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.rbDaily.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.rbDaily.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbDaily.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbDaily.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rbDaily.Location = new System.Drawing.Point(16, 13);
            this.rbDaily.Name = "rbDaily";
            this.rbDaily.Size = new System.Drawing.Size(100, 38);
            this.rbDaily.TabIndex = 0;
            this.rbDaily.TabStop = true;
            this.rbDaily.Text = "Günlük";
            this.rbDaily.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbDaily.UseVisualStyleBackColor = false;
            this.rbDaily.CheckedChanged += new System.EventHandler(this.rbPeriod_CheckedChanged);
            // 
            // rbWeekly
            // 
            this.rbWeekly.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbWeekly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.rbWeekly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbWeekly.FlatAppearance.BorderSize = 0;
            this.rbWeekly.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.rbWeekly.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.rbWeekly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbWeekly.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbWeekly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rbWeekly.Location = new System.Drawing.Point(122, 13);
            this.rbWeekly.Name = "rbWeekly";
            this.rbWeekly.Size = new System.Drawing.Size(100, 38);
            this.rbWeekly.TabIndex = 1;
            this.rbWeekly.Text = "Haftalık";
            this.rbWeekly.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbWeekly.UseVisualStyleBackColor = false;
            this.rbWeekly.CheckedChanged += new System.EventHandler(this.rbPeriod_CheckedChanged);
            // 
            // rbMonthly
            // 
            this.rbMonthly.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.rbMonthly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbMonthly.FlatAppearance.BorderSize = 0;
            this.rbMonthly.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.rbMonthly.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.rbMonthly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbMonthly.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbMonthly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rbMonthly.Location = new System.Drawing.Point(228, 13);
            this.rbMonthly.Name = "rbMonthly";
            this.rbMonthly.Size = new System.Drawing.Size(100, 38);
            this.rbMonthly.TabIndex = 2;
            this.rbMonthly.Text = "Aylık";
            this.rbMonthly.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbMonthly.UseVisualStyleBackColor = false;
            this.rbMonthly.CheckedChanged += new System.EventHandler(this.rbPeriod_CheckedChanged);
            // 
            // rbYearly
            // 
            this.rbYearly.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbYearly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.rbYearly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbYearly.FlatAppearance.BorderSize = 0;
            this.rbYearly.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.rbYearly.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.rbYearly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbYearly.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbYearly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rbYearly.Location = new System.Drawing.Point(334, 13);
            this.rbYearly.Name = "rbYearly";
            this.rbYearly.Size = new System.Drawing.Size(100, 38);
            this.rbYearly.TabIndex = 3;
            this.rbYearly.Text = "Yıllık";
            this.rbYearly.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbYearly.UseVisualStyleBackColor = false;
            this.rbYearly.CheckedChanged += new System.EventHandler(this.rbPeriod_CheckedChanged);
            // 
            // lblPeriodRange
            // 
            this.lblPeriodRange.AutoSize = true;
            this.lblPeriodRange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPeriodRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPeriodRange.Location = new System.Drawing.Point(454, 22);
            this.lblPeriodRange.Name = "lblPeriodRange";
            this.lblPeriodRange.TabIndex = 4;
            this.lblPeriodRange.Text = "-";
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
            // FrmIncome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.pnlPeriod);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmIncome";
            this.ShowInTaskbar = false;
            this.Text = "Gelir Takibi";
            this.Load += new System.EventHandler(this.FrmIncome_Load);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlIncomeChartCard.ResumeLayout(false);
            this.pnlIncomeChartCard.PerformLayout();
            this.pnlIncomeCanvas.ResumeLayout(false);
            this.pnlIncomeCanvas.PerformLayout();
            this.pnlGapRight.ResumeLayout(false);
            this.pnlGapRight.PerformLayout();
            this.pnlIncomeTableCard.ResumeLayout(false);
            this.pnlIncomeTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).EndInit();
            this.pnlGap2.ResumeLayout(false);
            this.pnlGap2.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.tlpStats.PerformLayout();
            this.pnlTotalIncome.ResumeLayout(false);
            this.pnlTotalIncome.PerformLayout();
            this.pnlPaid.ResumeLayout(false);
            this.pnlPaid.PerformLayout();
            this.pnlPending.ResumeLayout(false);
            this.pnlPending.PerformLayout();
            this.pnlCancelled.ResumeLayout(false);
            this.pnlCancelled.PerformLayout();
            this.pnlGap1.ResumeLayout(false);
            this.pnlGap1.PerformLayout();
            this.pnlPeriod.ResumeLayout(false);
            this.pnlPeriod.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlIncomeChartCard;
        private System.Windows.Forms.Panel pnlIncomeCanvas;
        private System.Windows.Forms.Label lblIncomeChartTitle;
        private System.Windows.Forms.Panel pnlGapRight;
        private System.Windows.Forms.Panel pnlIncomeTableCard;
        private System.Windows.Forms.DataGridView dgvIncome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelled;
        private System.Windows.Forms.Label lblIncomeTableTitle;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTotalIncome;
        private System.Windows.Forms.Label lblTotalIncomeIcon;
        private System.Windows.Forms.Label lblTotalIncomeTitle;
        private System.Windows.Forms.Label lblTotalIncomeValue;
        private System.Windows.Forms.Label lblTotalIncomeDesc;
        private System.Windows.Forms.Panel pnlPaid;
        private System.Windows.Forms.Label lblPaidIcon;
        private System.Windows.Forms.Label lblPaidTitle;
        private System.Windows.Forms.Label lblPaidValue;
        private System.Windows.Forms.Label lblPaidDesc;
        private System.Windows.Forms.Panel pnlPending;
        private System.Windows.Forms.Label lblPendingIcon;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Label lblPendingValue;
        private System.Windows.Forms.Label lblPendingDesc;
        private System.Windows.Forms.Panel pnlCancelled;
        private System.Windows.Forms.Label lblCancelledIcon;
        private System.Windows.Forms.Label lblCancelledTitle;
        private System.Windows.Forms.Label lblCancelledValue;
        private System.Windows.Forms.Label lblCancelledDesc;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.Panel pnlPeriod;
        private System.Windows.Forms.RadioButton rbDaily;
        private System.Windows.Forms.RadioButton rbWeekly;
        private System.Windows.Forms.RadioButton rbMonthly;
        private System.Windows.Forms.RadioButton rbYearly;
        private System.Windows.Forms.Label lblPeriodRange;
        private System.Windows.Forms.Button btnExport;
    }
}
