namespace HaliSahaYonetim.Forms
{
    partial class FrmReports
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
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChartDailyCard = new System.Windows.Forms.Panel();
            this.pnlChartDailyCanvas = new System.Windows.Forms.Panel();
            this.lblChartDailyTitle = new System.Windows.Forms.Label();
            this.pnlChartUsageCard = new System.Windows.Forms.Panel();
            this.pnlChartUsageCanvas = new System.Windows.Forms.Panel();
            this.lblChartUsageTitle = new System.Windows.Forms.Label();
            this.pnlChartIncomeCard = new System.Windows.Forms.Panel();
            this.pnlChartIncomeCanvas = new System.Windows.Forms.Panel();
            this.lblChartIncomeTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalReservations = new System.Windows.Forms.Panel();
            this.lblTotalReservationsIcon = new System.Windows.Forms.Label();
            this.lblTotalReservationsTitle = new System.Windows.Forms.Label();
            this.lblTotalReservationsValue = new System.Windows.Forms.Label();
            this.lblTotalReservationsDesc = new System.Windows.Forms.Label();
            this.pnlTotalIncome = new System.Windows.Forms.Panel();
            this.lblTotalIncomeIcon = new System.Windows.Forms.Label();
            this.lblTotalIncomeTitle = new System.Windows.Forms.Label();
            this.lblTotalIncomeValue = new System.Windows.Forms.Label();
            this.lblTotalIncomeDesc = new System.Windows.Forms.Label();
            this.pnlAverageFee = new System.Windows.Forms.Panel();
            this.lblAverageFeeIcon = new System.Windows.Forms.Label();
            this.lblAverageFeeTitle = new System.Windows.Forms.Label();
            this.lblAverageFeeValue = new System.Windows.Forms.Label();
            this.lblAverageFeeDesc = new System.Windows.Forms.Label();
            this.pnlTopField = new System.Windows.Forms.Panel();
            this.lblTopFieldIcon = new System.Windows.Forms.Label();
            this.lblTopFieldTitle = new System.Windows.Forms.Label();
            this.lblTopFieldValue = new System.Windows.Forms.Label();
            this.lblTopFieldDesc = new System.Windows.Forms.Label();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblField = new System.Windows.Forms.Label();
            this.cmbField = new System.Windows.Forms.ComboBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnExportReport = new System.Windows.Forms.Button();
            this.tlpCharts.SuspendLayout();
            this.pnlChartDailyCard.SuspendLayout();
            this.pnlChartDailyCanvas.SuspendLayout();
            this.pnlChartUsageCard.SuspendLayout();
            this.pnlChartUsageCanvas.SuspendLayout();
            this.pnlChartIncomeCard.SuspendLayout();
            this.pnlChartIncomeCanvas.SuspendLayout();
            this.pnlGap2.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalReservations.SuspendLayout();
            this.pnlTotalIncome.SuspendLayout();
            this.pnlAverageFee.SuspendLayout();
            this.pnlTopField.SuspendLayout();
            this.pnlGap1.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.RowCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.pnlChartDailyCard, 0, 0);
            this.tlpCharts.Controls.Add(this.pnlChartUsageCard, 1, 0);
            this.tlpCharts.Controls.Add(this.pnlChartIncomeCard, 0, 1);
            this.tlpCharts.SetRowSpan(this.pnlChartUsageCard, 2);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Location = new System.Drawing.Point(0, 212);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.Size = new System.Drawing.Size(1000, 404);
            this.tlpCharts.TabIndex = 0;
            // 
            // pnlChartDailyCard
            // 
            this.pnlChartDailyCard.Controls.Add(this.pnlChartDailyCanvas);
            this.pnlChartDailyCard.Controls.Add(this.lblChartDailyTitle);
            this.pnlChartDailyCard.BackColor = System.Drawing.Color.White;
            this.pnlChartDailyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartDailyCard.Location = new System.Drawing.Point(0, 0);
            this.pnlChartDailyCard.Margin = new System.Windows.Forms.Padding(0, 0, 15, 15);
            this.pnlChartDailyCard.Name = "pnlChartDailyCard";
            this.pnlChartDailyCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlChartDailyCard.Size = new System.Drawing.Size(300, 200);
            this.pnlChartDailyCard.TabIndex = 0;
            this.pnlChartDailyCard.Tag = "card";
            // 
            // pnlChartDailyCanvas
            // 
            this.pnlChartDailyCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartDailyCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartDailyCanvas.Location = new System.Drawing.Point(14, 42);
            this.pnlChartDailyCanvas.Name = "pnlChartDailyCanvas";
            this.pnlChartDailyCanvas.Size = new System.Drawing.Size(272, 148);
            this.pnlChartDailyCanvas.TabIndex = 0;
            this.pnlChartDailyCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartDailyCanvas_Paint);
            this.pnlChartDailyCanvas.Resize += new System.EventHandler(this.ChartCanvas_Resize);
            // 
            // lblChartDailyTitle
            // 
            this.lblChartDailyTitle.AutoSize = false;
            this.lblChartDailyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartDailyTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblChartDailyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblChartDailyTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartDailyTitle.Name = "lblChartDailyTitle";
            this.lblChartDailyTitle.Size = new System.Drawing.Size(300, 32);
            this.lblChartDailyTitle.TabIndex = 1;
            this.lblChartDailyTitle.Text = "▥  Günlük Rezervasyon Sayısı";
            this.lblChartDailyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlChartUsageCard
            // 
            this.pnlChartUsageCard.Controls.Add(this.pnlChartUsageCanvas);
            this.pnlChartUsageCard.Controls.Add(this.lblChartUsageTitle);
            this.pnlChartUsageCard.BackColor = System.Drawing.Color.White;
            this.pnlChartUsageCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartUsageCard.Location = new System.Drawing.Point(0, 0);
            this.pnlChartUsageCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlChartUsageCard.Name = "pnlChartUsageCard";
            this.pnlChartUsageCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlChartUsageCard.Size = new System.Drawing.Size(300, 200);
            this.pnlChartUsageCard.TabIndex = 1;
            this.pnlChartUsageCard.Tag = "card";
            // 
            // pnlChartUsageCanvas
            // 
            this.pnlChartUsageCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartUsageCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartUsageCanvas.Location = new System.Drawing.Point(14, 42);
            this.pnlChartUsageCanvas.Name = "pnlChartUsageCanvas";
            this.pnlChartUsageCanvas.Size = new System.Drawing.Size(272, 148);
            this.pnlChartUsageCanvas.TabIndex = 0;
            this.pnlChartUsageCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartUsageCanvas_Paint);
            this.pnlChartUsageCanvas.Resize += new System.EventHandler(this.ChartCanvas_Resize);
            // 
            // lblChartUsageTitle
            // 
            this.lblChartUsageTitle.AutoSize = false;
            this.lblChartUsageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartUsageTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblChartUsageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblChartUsageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartUsageTitle.Name = "lblChartUsageTitle";
            this.lblChartUsageTitle.Size = new System.Drawing.Size(300, 32);
            this.lblChartUsageTitle.TabIndex = 1;
            this.lblChartUsageTitle.Text = "▥  Saha Kullanım Oranı";
            this.lblChartUsageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlChartIncomeCard
            // 
            this.pnlChartIncomeCard.Controls.Add(this.pnlChartIncomeCanvas);
            this.pnlChartIncomeCard.Controls.Add(this.lblChartIncomeTitle);
            this.pnlChartIncomeCard.BackColor = System.Drawing.Color.White;
            this.pnlChartIncomeCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartIncomeCard.Location = new System.Drawing.Point(0, 0);
            this.pnlChartIncomeCard.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlChartIncomeCard.Name = "pnlChartIncomeCard";
            this.pnlChartIncomeCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlChartIncomeCard.Size = new System.Drawing.Size(300, 200);
            this.pnlChartIncomeCard.TabIndex = 2;
            this.pnlChartIncomeCard.Tag = "card";
            // 
            // pnlChartIncomeCanvas
            // 
            this.pnlChartIncomeCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartIncomeCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartIncomeCanvas.Location = new System.Drawing.Point(14, 42);
            this.pnlChartIncomeCanvas.Name = "pnlChartIncomeCanvas";
            this.pnlChartIncomeCanvas.Size = new System.Drawing.Size(272, 148);
            this.pnlChartIncomeCanvas.TabIndex = 0;
            this.pnlChartIncomeCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartIncomeCanvas_Paint);
            this.pnlChartIncomeCanvas.Resize += new System.EventHandler(this.ChartCanvas_Resize);
            // 
            // lblChartIncomeTitle
            // 
            this.lblChartIncomeTitle.AutoSize = false;
            this.lblChartIncomeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartIncomeTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblChartIncomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblChartIncomeTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartIncomeTitle.Name = "lblChartIncomeTitle";
            this.lblChartIncomeTitle.Size = new System.Drawing.Size(300, 32);
            this.lblChartIncomeTitle.TabIndex = 1;
            this.lblChartIncomeTitle.Text = "↗  Gelir Grafiği";
            this.lblChartIncomeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlGap2
            // 
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 197);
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
            this.tlpStats.Controls.Add(this.pnlTotalReservations, 0, 0);
            this.tlpStats.Controls.Add(this.pnlTotalIncome, 1, 0);
            this.tlpStats.Controls.Add(this.pnlAverageFee, 2, 0);
            this.tlpStats.Controls.Add(this.pnlTopField, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(0, 87);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.Size = new System.Drawing.Size(1000, 110);
            this.tlpStats.TabIndex = 2;
            // 
            // pnlTotalReservations
            // 
            this.pnlTotalReservations.Controls.Add(this.lblTotalReservationsIcon);
            this.pnlTotalReservations.Controls.Add(this.lblTotalReservationsTitle);
            this.pnlTotalReservations.Controls.Add(this.lblTotalReservationsValue);
            this.pnlTotalReservations.Controls.Add(this.lblTotalReservationsDesc);
            this.pnlTotalReservations.BackColor = System.Drawing.Color.White;
            this.pnlTotalReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalReservations.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalReservations.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlTotalReservations.Name = "pnlTotalReservations";
            this.pnlTotalReservations.Size = new System.Drawing.Size(235, 110);
            this.pnlTotalReservations.TabIndex = 0;
            this.pnlTotalReservations.Tag = "card";
            // 
            // lblTotalReservationsIcon
            // 
            this.lblTotalReservationsIcon.AutoSize = false;
            this.lblTotalReservationsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblTotalReservationsIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalReservationsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTotalReservationsIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTotalReservationsIcon.Name = "lblTotalReservationsIcon";
            this.lblTotalReservationsIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTotalReservationsIcon.TabIndex = 0;
            this.lblTotalReservationsIcon.Tag = "card";
            this.lblTotalReservationsIcon.Text = "📅";
            this.lblTotalReservationsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalReservationsTitle
            // 
            this.lblTotalReservationsTitle.AutoSize = true;
            this.lblTotalReservationsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalReservationsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalReservationsTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTotalReservationsTitle.Name = "lblTotalReservationsTitle";
            this.lblTotalReservationsTitle.TabIndex = 1;
            this.lblTotalReservationsTitle.Text = "TOPLAM REZERVASYON";
            // 
            // lblTotalReservationsValue
            // 
            this.lblTotalReservationsValue.AutoSize = true;
            this.lblTotalReservationsValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalReservationsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalReservationsValue.Location = new System.Drawing.Point(76, 38);
            this.lblTotalReservationsValue.Name = "lblTotalReservationsValue";
            this.lblTotalReservationsValue.TabIndex = 2;
            this.lblTotalReservationsValue.Text = "0";
            // 
            // lblTotalReservationsDesc
            // 
            this.lblTotalReservationsDesc.AutoSize = true;
            this.lblTotalReservationsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalReservationsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalReservationsDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTotalReservationsDesc.Name = "lblTotalReservationsDesc";
            this.lblTotalReservationsDesc.TabIndex = 3;
            this.lblTotalReservationsDesc.Text = "Seçili tarih aralığında";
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
            this.pnlTotalIncome.TabIndex = 1;
            this.pnlTotalIncome.Tag = "card";
            // 
            // lblTotalIncomeIcon
            // 
            this.lblTotalIncomeIcon.AutoSize = false;
            this.lblTotalIncomeIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblTotalIncomeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalIncomeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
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
            this.lblTotalIncomeDesc.Text = "Ödenmiş rezervasyonlar";
            // 
            // pnlAverageFee
            // 
            this.pnlAverageFee.Controls.Add(this.lblAverageFeeIcon);
            this.pnlAverageFee.Controls.Add(this.lblAverageFeeTitle);
            this.pnlAverageFee.Controls.Add(this.lblAverageFeeValue);
            this.pnlAverageFee.Controls.Add(this.lblAverageFeeDesc);
            this.pnlAverageFee.BackColor = System.Drawing.Color.White;
            this.pnlAverageFee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAverageFee.Location = new System.Drawing.Point(0, 0);
            this.pnlAverageFee.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.pnlAverageFee.Name = "pnlAverageFee";
            this.pnlAverageFee.Size = new System.Drawing.Size(235, 110);
            this.pnlAverageFee.TabIndex = 2;
            this.pnlAverageFee.Tag = "card";
            // 
            // lblAverageFeeIcon
            // 
            this.lblAverageFeeIcon.AutoSize = false;
            this.lblAverageFeeIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.lblAverageFeeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageFeeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(51)))), ((int)(((byte)(234)))));
            this.lblAverageFeeIcon.Location = new System.Drawing.Point(18, 18);
            this.lblAverageFeeIcon.Name = "lblAverageFeeIcon";
            this.lblAverageFeeIcon.Size = new System.Drawing.Size(48, 48);
            this.lblAverageFeeIcon.TabIndex = 0;
            this.lblAverageFeeIcon.Tag = "card";
            this.lblAverageFeeIcon.Text = "🧮";
            this.lblAverageFeeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverageFeeTitle
            // 
            this.lblAverageFeeTitle.AutoSize = true;
            this.lblAverageFeeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageFeeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAverageFeeTitle.Location = new System.Drawing.Point(78, 20);
            this.lblAverageFeeTitle.Name = "lblAverageFeeTitle";
            this.lblAverageFeeTitle.TabIndex = 1;
            this.lblAverageFeeTitle.Text = "ORTALAMA ÜCRET";
            // 
            // lblAverageFeeValue
            // 
            this.lblAverageFeeValue.AutoSize = true;
            this.lblAverageFeeValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageFeeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAverageFeeValue.Location = new System.Drawing.Point(76, 38);
            this.lblAverageFeeValue.Name = "lblAverageFeeValue";
            this.lblAverageFeeValue.TabIndex = 2;
            this.lblAverageFeeValue.Text = "₺0";
            // 
            // lblAverageFeeDesc
            // 
            this.lblAverageFeeDesc.AutoSize = true;
            this.lblAverageFeeDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageFeeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAverageFeeDesc.Location = new System.Drawing.Point(19, 80);
            this.lblAverageFeeDesc.Name = "lblAverageFeeDesc";
            this.lblAverageFeeDesc.TabIndex = 3;
            this.lblAverageFeeDesc.Text = "Rezervasyon başına";
            // 
            // pnlTopField
            // 
            this.pnlTopField.Controls.Add(this.lblTopFieldIcon);
            this.pnlTopField.Controls.Add(this.lblTopFieldTitle);
            this.pnlTopField.Controls.Add(this.lblTopFieldValue);
            this.pnlTopField.Controls.Add(this.lblTopFieldDesc);
            this.pnlTopField.BackColor = System.Drawing.Color.White;
            this.pnlTopField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopField.Location = new System.Drawing.Point(0, 0);
            this.pnlTopField.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTopField.Name = "pnlTopField";
            this.pnlTopField.Size = new System.Drawing.Size(235, 110);
            this.pnlTopField.TabIndex = 3;
            this.pnlTopField.Tag = "card";
            // 
            // lblTopFieldIcon
            // 
            this.lblTopFieldIcon.AutoSize = false;
            this.lblTopFieldIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(249)))), ((int)(((byte)(195)))));
            this.lblTopFieldIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTopFieldIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblTopFieldIcon.Location = new System.Drawing.Point(18, 18);
            this.lblTopFieldIcon.Name = "lblTopFieldIcon";
            this.lblTopFieldIcon.Size = new System.Drawing.Size(48, 48);
            this.lblTopFieldIcon.TabIndex = 0;
            this.lblTopFieldIcon.Tag = "card";
            this.lblTopFieldIcon.Text = "🏆";
            this.lblTopFieldIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTopFieldTitle
            // 
            this.lblTopFieldTitle.AutoSize = true;
            this.lblTopFieldTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTopFieldTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTopFieldTitle.Location = new System.Drawing.Point(78, 20);
            this.lblTopFieldTitle.Name = "lblTopFieldTitle";
            this.lblTopFieldTitle.TabIndex = 1;
            this.lblTopFieldTitle.Text = "EN ÇOK KULLANILAN";
            // 
            // lblTopFieldValue
            // 
            this.lblTopFieldValue.AutoSize = true;
            this.lblTopFieldValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTopFieldValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTopFieldValue.Location = new System.Drawing.Point(76, 38);
            this.lblTopFieldValue.Name = "lblTopFieldValue";
            this.lblTopFieldValue.TabIndex = 2;
            this.lblTopFieldValue.Text = "-";
            // 
            // lblTopFieldDesc
            // 
            this.lblTopFieldDesc.AutoSize = true;
            this.lblTopFieldDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTopFieldDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTopFieldDesc.Location = new System.Drawing.Point(19, 80);
            this.lblTopFieldDesc.Name = "lblTopFieldDesc";
            this.lblTopFieldDesc.TabIndex = 3;
            this.lblTopFieldDesc.Text = "Saha";
            // 
            // pnlGap1
            // 
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 72);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(1000, 15);
            this.pnlGap1.TabIndex = 3;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblStartDate);
            this.pnlFilter.Controls.Add(this.dtpStart);
            this.pnlFilter.Controls.Add(this.lblEndDate);
            this.pnlFilter.Controls.Add(this.dtpEnd);
            this.pnlFilter.Controls.Add(this.lblField);
            this.pnlFilter.Controls.Add(this.cmbField);
            this.pnlFilter.Controls.Add(this.lblMethod);
            this.pnlFilter.Controls.Add(this.cmbMethod);
            this.pnlFilter.Controls.Add(this.btnApply);
            this.pnlFilter.Controls.Add(this.btnExportReport);
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1000, 72);
            this.pnlFilter.TabIndex = 4;
            this.pnlFilter.Tag = "card";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStartDate.Location = new System.Drawing.Point(20, 10);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "Başlangıç Tarihi";
            // 
            // dtpStart
            // 
            this.dtpStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(20, 32);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(130, 25);
            this.dtpStart.TabIndex = 1;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEndDate.Location = new System.Drawing.Point(165, 10);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.TabIndex = 2;
            this.lblEndDate.Text = "Bitiş Tarihi";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(165, 32);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(130, 25);
            this.dtpEnd.TabIndex = 3;
            // 
            // lblField
            // 
            this.lblField.AutoSize = true;
            this.lblField.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblField.Location = new System.Drawing.Point(310, 10);
            this.lblField.Name = "lblField";
            this.lblField.TabIndex = 4;
            this.lblField.Text = "Saha";
            // 
            // cmbField
            // 
            this.cmbField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbField.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbField.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbField.FormattingEnabled = true;
            this.cmbField.Location = new System.Drawing.Point(310, 32);
            this.cmbField.Name = "cmbField";
            this.cmbField.Size = new System.Drawing.Size(140, 27);
            this.cmbField.TabIndex = 5;
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblMethod.Location = new System.Drawing.Point(465, 10);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.TabIndex = 6;
            this.lblMethod.Text = "Ödeme Yöntemi";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Location = new System.Drawing.Point(465, 32);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(150, 27);
            this.cmbMethod.TabIndex = 7;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(635, 26);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(110, 36);
            this.btnApply.TabIndex = 8;
            this.btnApply.Text = "Uygula";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnExportReport
            // 
            this.btnExportReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnExportReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportReport.FlatAppearance.BorderSize = 0;
            this.btnExportReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExportReport.ForeColor = System.Drawing.Color.White;
            this.btnExportReport.Location = new System.Drawing.Point(830, 26);
            this.btnExportReport.Name = "btnExportReport";
            this.btnExportReport.Size = new System.Drawing.Size(150, 36);
            this.btnExportReport.TabIndex = 9;
            this.btnExportReport.Text = "⬇  Rapor Al (CSV)";
            this.btnExportReport.UseVisualStyleBackColor = false;
            this.btnExportReport.Click += new System.EventHandler(this.btnExportReport_Click);
            // 
            // FrmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.tlpStats);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmReports";
            this.ShowInTaskbar = false;
            this.Text = "Raporlar";
            this.Load += new System.EventHandler(this.FrmReports_Load);
            this.tlpCharts.ResumeLayout(false);
            this.tlpCharts.PerformLayout();
            this.pnlChartDailyCard.ResumeLayout(false);
            this.pnlChartDailyCard.PerformLayout();
            this.pnlChartDailyCanvas.ResumeLayout(false);
            this.pnlChartDailyCanvas.PerformLayout();
            this.pnlChartUsageCard.ResumeLayout(false);
            this.pnlChartUsageCard.PerformLayout();
            this.pnlChartUsageCanvas.ResumeLayout(false);
            this.pnlChartUsageCanvas.PerformLayout();
            this.pnlChartIncomeCard.ResumeLayout(false);
            this.pnlChartIncomeCard.PerformLayout();
            this.pnlChartIncomeCanvas.ResumeLayout(false);
            this.pnlChartIncomeCanvas.PerformLayout();
            this.pnlGap2.ResumeLayout(false);
            this.pnlGap2.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.tlpStats.PerformLayout();
            this.pnlTotalReservations.ResumeLayout(false);
            this.pnlTotalReservations.PerformLayout();
            this.pnlTotalIncome.ResumeLayout(false);
            this.pnlTotalIncome.PerformLayout();
            this.pnlAverageFee.ResumeLayout(false);
            this.pnlAverageFee.PerformLayout();
            this.pnlTopField.ResumeLayout(false);
            this.pnlTopField.PerformLayout();
            this.pnlGap1.ResumeLayout(false);
            this.pnlGap1.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.Panel pnlChartDailyCard;
        private System.Windows.Forms.Panel pnlChartDailyCanvas;
        private System.Windows.Forms.Label lblChartDailyTitle;
        private System.Windows.Forms.Panel pnlChartUsageCard;
        private System.Windows.Forms.Panel pnlChartUsageCanvas;
        private System.Windows.Forms.Label lblChartUsageTitle;
        private System.Windows.Forms.Panel pnlChartIncomeCard;
        private System.Windows.Forms.Panel pnlChartIncomeCanvas;
        private System.Windows.Forms.Label lblChartIncomeTitle;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTotalReservations;
        private System.Windows.Forms.Label lblTotalReservationsIcon;
        private System.Windows.Forms.Label lblTotalReservationsTitle;
        private System.Windows.Forms.Label lblTotalReservationsValue;
        private System.Windows.Forms.Label lblTotalReservationsDesc;
        private System.Windows.Forms.Panel pnlTotalIncome;
        private System.Windows.Forms.Label lblTotalIncomeIcon;
        private System.Windows.Forms.Label lblTotalIncomeTitle;
        private System.Windows.Forms.Label lblTotalIncomeValue;
        private System.Windows.Forms.Label lblTotalIncomeDesc;
        private System.Windows.Forms.Panel pnlAverageFee;
        private System.Windows.Forms.Label lblAverageFeeIcon;
        private System.Windows.Forms.Label lblAverageFeeTitle;
        private System.Windows.Forms.Label lblAverageFeeValue;
        private System.Windows.Forms.Label lblAverageFeeDesc;
        private System.Windows.Forms.Panel pnlTopField;
        private System.Windows.Forms.Label lblTopFieldIcon;
        private System.Windows.Forms.Label lblTopFieldTitle;
        private System.Windows.Forms.Label lblTopFieldValue;
        private System.Windows.Forms.Label lblTopFieldDesc;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblField;
        private System.Windows.Forms.ComboBox cmbField;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnExportReport;
    }
}
