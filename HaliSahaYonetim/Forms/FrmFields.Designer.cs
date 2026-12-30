namespace HaliSahaYonetim.Forms
{
    partial class FrmFields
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
            this.flpFields = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblFieldsTitle = new System.Windows.Forms.Label();
            this.lblFieldsSummary = new System.Windows.Forms.Label();
            this.lblLegendAvailable = new System.Windows.Forms.Label();
            this.lblLegendBusy = new System.Windows.Forms.Label();
            this.lblLegendMaintenance = new System.Windows.Forms.Label();
            this.btnAddField = new System.Windows.Forms.Button();
            this.flpFields.SuspendLayout();
            this.pnlGap.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpFields
            // 
            this.flpFields.AutoScroll = true;
            this.flpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFields.Location = new System.Drawing.Point(0, 79);
            this.flpFields.Name = "flpFields";
            this.flpFields.Size = new System.Drawing.Size(1000, 537);
            this.flpFields.TabIndex = 0;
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
            this.pnlToolbar.Controls.Add(this.lblFieldsTitle);
            this.pnlToolbar.Controls.Add(this.lblFieldsSummary);
            this.pnlToolbar.Controls.Add(this.lblLegendAvailable);
            this.pnlToolbar.Controls.Add(this.lblLegendBusy);
            this.pnlToolbar.Controls.Add(this.lblLegendMaintenance);
            this.pnlToolbar.Controls.Add(this.btnAddField);
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1000, 64);
            this.pnlToolbar.TabIndex = 2;
            this.pnlToolbar.Tag = "card";
            // 
            // lblFieldsTitle
            // 
            this.lblFieldsTitle.AutoSize = true;
            this.lblFieldsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFieldsTitle.Location = new System.Drawing.Point(20, 10);
            this.lblFieldsTitle.Name = "lblFieldsTitle";
            this.lblFieldsTitle.TabIndex = 0;
            this.lblFieldsTitle.Text = "Tüm Sahalar";
            // 
            // lblFieldsSummary
            // 
            this.lblFieldsSummary.AutoSize = true;
            this.lblFieldsSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldsSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFieldsSummary.Location = new System.Drawing.Point(21, 36);
            this.lblFieldsSummary.Name = "lblFieldsSummary";
            this.lblFieldsSummary.TabIndex = 1;
            this.lblFieldsSummary.Text = "-";
            // 
            // lblLegendAvailable
            // 
            this.lblLegendAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendAvailable.AutoSize = false;
            this.lblLegendAvailable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblLegendAvailable.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLegendAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblLegendAvailable.Location = new System.Drawing.Point(570, 18);
            this.lblLegendAvailable.Name = "lblLegendAvailable";
            this.lblLegendAvailable.Size = new System.Drawing.Size(86, 28);
            this.lblLegendAvailable.TabIndex = 2;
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
            this.lblLegendBusy.Location = new System.Drawing.Point(662, 18);
            this.lblLegendBusy.Name = "lblLegendBusy";
            this.lblLegendBusy.Size = new System.Drawing.Size(80, 28);
            this.lblLegendBusy.TabIndex = 3;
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
            this.lblLegendMaintenance.Location = new System.Drawing.Point(748, 18);
            this.lblLegendMaintenance.Name = "lblLegendMaintenance";
            this.lblLegendMaintenance.Size = new System.Drawing.Size(92, 28);
            this.lblLegendMaintenance.TabIndex = 4;
            this.lblLegendMaintenance.Tag = "badge";
            this.lblLegendMaintenance.Text = "● Bakımda";
            this.lblLegendMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddField
            // 
            this.btnAddField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnAddField.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddField.FlatAppearance.BorderSize = 0;
            this.btnAddField.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnAddField.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddField.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAddField.ForeColor = System.Drawing.Color.White;
            this.btnAddField.Location = new System.Drawing.Point(850, 13);
            this.btnAddField.Name = "btnAddField";
            this.btnAddField.Size = new System.Drawing.Size(130, 38);
            this.btnAddField.TabIndex = 5;
            this.btnAddField.Text = "+  Yeni Saha";
            this.btnAddField.UseVisualStyleBackColor = false;
            this.btnAddField.Click += new System.EventHandler(this.btnAddField_Click);
            // 
            // FrmFields
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.flpFields);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmFields";
            this.ShowInTaskbar = false;
            this.Text = "Sahalar";
            this.Load += new System.EventHandler(this.FrmFields_Load);
            this.flpFields.ResumeLayout(false);
            this.flpFields.PerformLayout();
            this.pnlGap.ResumeLayout(false);
            this.pnlGap.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpFields;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblFieldsTitle;
        private System.Windows.Forms.Label lblFieldsSummary;
        private System.Windows.Forms.Label lblLegendAvailable;
        private System.Windows.Forms.Label lblLegendBusy;
        private System.Windows.Forms.Label lblLegendMaintenance;
        private System.Windows.Forms.Button btnAddField;
    }
}
