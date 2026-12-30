namespace HaliSahaYonetim.Forms
{
    partial class FrmAddField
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
            this.lblFieldName = new System.Windows.Forms.Label();
            this.txtFieldName = new System.Windows.Forms.TextBox();
            this.lblFieldType = new System.Windows.Forms.Label();
            this.cmbFieldType = new System.Windows.Forms.ComboBox();
            this.lblDayPrice = new System.Windows.Forms.Label();
            this.numDayPrice = new System.Windows.Forms.NumericUpDown();
            this.lblNightPrice = new System.Windows.Forms.Label();
            this.numNightPrice = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.chkIndoor = new System.Windows.Forms.CheckBox();
            this.chkLighting = new System.Windows.Forms.CheckBox();
            this.chkMaintenance = new System.Windows.Forms.CheckBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.numDayPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNightPrice)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.pnlFooterLine.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.lblFieldName);
            this.pnlBody.Controls.Add(this.txtFieldName);
            this.pnlBody.Controls.Add(this.lblFieldType);
            this.pnlBody.Controls.Add(this.cmbFieldType);
            this.pnlBody.Controls.Add(this.lblDayPrice);
            this.pnlBody.Controls.Add(this.numDayPrice);
            this.pnlBody.Controls.Add(this.lblNightPrice);
            this.pnlBody.Controls.Add(this.numNightPrice);
            this.pnlBody.Controls.Add(this.lblDescription);
            this.pnlBody.Controls.Add(this.txtDescription);
            this.pnlBody.Controls.Add(this.chkIndoor);
            this.pnlBody.Controls.Add(this.chkLighting);
            this.pnlBody.Controls.Add(this.chkMaintenance);
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 72);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(480, 296);
            this.pnlBody.TabIndex = 0;
            // 
            // lblFieldName
            // 
            this.lblFieldName.AutoSize = true;
            this.lblFieldName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFieldName.Location = new System.Drawing.Point(24, 18);
            this.lblFieldName.Name = "lblFieldName";
            this.lblFieldName.TabIndex = 0;
            this.lblFieldName.Text = "Saha Adı *";
            // 
            // txtFieldName
            // 
            this.txtFieldName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFieldName.Location = new System.Drawing.Point(24, 40);
            this.txtFieldName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFieldName.MaxLength = 30;
            this.txtFieldName.Name = "txtFieldName";
            this.txtFieldName.Size = new System.Drawing.Size(210, 26);
            this.txtFieldName.TabIndex = 1;
            // 
            // lblFieldType
            // 
            this.lblFieldType.AutoSize = true;
            this.lblFieldType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFieldType.Location = new System.Drawing.Point(246, 18);
            this.lblFieldType.Name = "lblFieldType";
            this.lblFieldType.TabIndex = 2;
            this.lblFieldType.Text = "Saha Tipi *";
            // 
            // cmbFieldType
            // 
            this.cmbFieldType.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbFieldType.Location = new System.Drawing.Point(246, 40);
            this.cmbFieldType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFieldType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFieldType.FormattingEnabled = true;
            this.cmbFieldType.Name = "cmbFieldType";
            this.cmbFieldType.Size = new System.Drawing.Size(210, 28);
            this.cmbFieldType.TabIndex = 3;
            // 
            // lblDayPrice
            // 
            this.lblDayPrice.AutoSize = true;
            this.lblDayPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDayPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblDayPrice.Location = new System.Drawing.Point(24, 80);
            this.lblDayPrice.Name = "lblDayPrice";
            this.lblDayPrice.TabIndex = 4;
            this.lblDayPrice.Text = "Gündüz Ücreti (₺) *";
            // 
            // numDayPrice
            // 
            this.numDayPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numDayPrice.Location = new System.Drawing.Point(24, 102);
            this.numDayPrice.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.numDayPrice.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numDayPrice.Increment = new decimal(new int[] {50, 0, 0, 0});
            this.numDayPrice.Value = new decimal(new int[] {750, 0, 0, 0});
            this.numDayPrice.Name = "numDayPrice";
            this.numDayPrice.Size = new System.Drawing.Size(210, 26);
            this.numDayPrice.TabIndex = 5;
            // 
            // lblNightPrice
            // 
            this.lblNightPrice.AutoSize = true;
            this.lblNightPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNightPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNightPrice.Location = new System.Drawing.Point(246, 80);
            this.lblNightPrice.Name = "lblNightPrice";
            this.lblNightPrice.TabIndex = 6;
            this.lblNightPrice.Text = "Akşam Ücreti (₺) *";
            // 
            // numNightPrice
            // 
            this.numNightPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numNightPrice.Location = new System.Drawing.Point(246, 102);
            this.numNightPrice.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.numNightPrice.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numNightPrice.Increment = new decimal(new int[] {50, 0, 0, 0});
            this.numNightPrice.Value = new decimal(new int[] {850, 0, 0, 0});
            this.numNightPrice.Name = "numNightPrice";
            this.numNightPrice.Size = new System.Drawing.Size(210, 26);
            this.numNightPrice.TabIndex = 7;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblDescription.Location = new System.Drawing.Point(24, 142);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Açıklama";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDescription.Location = new System.Drawing.Point(24, 164);
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.MaxLength = 100;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(432, 26);
            this.txtDescription.TabIndex = 9;
            // 
            // chkIndoor
            // 
            this.chkIndoor.AutoSize = true;
            this.chkIndoor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkIndoor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkIndoor.Location = new System.Drawing.Point(24, 212);
            this.chkIndoor.Name = "chkIndoor";
            this.chkIndoor.TabIndex = 10;
            this.chkIndoor.Text = "Kapalı saha";
            // 
            // chkLighting
            // 
            this.chkLighting.AutoSize = true;
            this.chkLighting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkLighting.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkLighting.Location = new System.Drawing.Point(170, 212);
            this.chkLighting.Checked = true;
            this.chkLighting.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLighting.Name = "chkLighting";
            this.chkLighting.TabIndex = 11;
            this.chkLighting.Text = "Işıklandırma var";
            // 
            // chkMaintenance
            // 
            this.chkMaintenance.AutoSize = true;
            this.chkMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkMaintenance.Location = new System.Drawing.Point(340, 212);
            this.chkMaintenance.Name = "chkMaintenance";
            this.chkMaintenance.TabIndex = 12;
            this.chkMaintenance.Text = "Bakımda";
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
            this.pnlFooter.Size = new System.Drawing.Size(480, 72);
            this.pnlFooter.TabIndex = 1;
            // 
            // pnlFooterLine
            // 
            this.pnlFooterLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlFooterLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterLine.Location = new System.Drawing.Point(0, 0);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(480, 1);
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
            this.btnCancel.Location = new System.Drawing.Point(206, 16);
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
            this.btnSave.Location = new System.Drawing.Point(326, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "✔  Kaydet";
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
            this.pnlHeader.Size = new System.Drawing.Size(480, 72);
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
            this.lblHeaderIcon.Text = "🏟";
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
            this.lblHeaderTitle.Text = "Yeni Saha";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(78, 42);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.TabIndex = 2;
            this.lblHeaderSubtitle.Text = "Saha bilgilerini girin.";
            // 
            // FrmAddField
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 440);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.CancelButton = this.btnCancel;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddField";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Saha";
            this.Load += new System.EventHandler(this.FrmAddField_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDayPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNightPrice)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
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
        private System.Windows.Forms.Label lblFieldName;
        private System.Windows.Forms.TextBox txtFieldName;
        private System.Windows.Forms.Label lblFieldType;
        private System.Windows.Forms.ComboBox cmbFieldType;
        private System.Windows.Forms.Label lblDayPrice;
        private System.Windows.Forms.NumericUpDown numDayPrice;
        private System.Windows.Forms.Label lblNightPrice;
        private System.Windows.Forms.NumericUpDown numNightPrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.CheckBox chkIndoor;
        private System.Windows.Forms.CheckBox chkLighting;
        private System.Windows.Forms.CheckBox chkMaintenance;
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
