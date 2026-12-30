namespace HaliSahaYonetim.Forms
{
    partial class FrmProfile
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
            this.pnlProfileCard = new System.Windows.Forms.Panel();
            this.pnlProfileBanner = new System.Windows.Forms.Panel();
            this.lblBannerText = new System.Windows.Forms.Label();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.lblProfileRole = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewPasswordRepeat = new System.Windows.Forms.Label();
            this.txtNewPasswordRepeat = new System.Windows.Forms.TextBox();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.pnlActivityCard = new System.Windows.Forms.Panel();
            this.flpActivity = new System.Windows.Forms.FlowLayoutPanel();
            this.lblActivityTitle = new System.Windows.Forms.Label();
            this.pnlProfileCard.SuspendLayout();
            this.pnlProfileBanner.SuspendLayout();
            this.pnlActivityCard.SuspendLayout();
            this.flpActivity.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlProfileCard
            // 
            this.pnlProfileCard.Controls.Add(this.pnlProfileBanner);
            this.pnlProfileCard.Controls.Add(this.lblAvatar);
            this.pnlProfileCard.Controls.Add(this.lblProfileName);
            this.pnlProfileCard.Controls.Add(this.lblProfileRole);
            this.pnlProfileCard.Controls.Add(this.lblUsername);
            this.pnlProfileCard.Controls.Add(this.txtUsername);
            this.pnlProfileCard.Controls.Add(this.lblFullName);
            this.pnlProfileCard.Controls.Add(this.txtFullName);
            this.pnlProfileCard.Controls.Add(this.lblEmail);
            this.pnlProfileCard.Controls.Add(this.txtEmail);
            this.pnlProfileCard.Controls.Add(this.lblPhone);
            this.pnlProfileCard.Controls.Add(this.txtPhone);
            this.pnlProfileCard.Controls.Add(this.lblPasswordTitle);
            this.pnlProfileCard.Controls.Add(this.lblCurrentPassword);
            this.pnlProfileCard.Controls.Add(this.txtCurrentPassword);
            this.pnlProfileCard.Controls.Add(this.lblNewPassword);
            this.pnlProfileCard.Controls.Add(this.txtNewPassword);
            this.pnlProfileCard.Controls.Add(this.lblNewPasswordRepeat);
            this.pnlProfileCard.Controls.Add(this.txtNewPasswordRepeat);
            this.pnlProfileCard.Controls.Add(this.btnSaveProfile);
            this.pnlProfileCard.BackColor = System.Drawing.Color.White;
            this.pnlProfileCard.Location = new System.Drawing.Point(0, 0);
            this.pnlProfileCard.Name = "pnlProfileCard";
            this.pnlProfileCard.Size = new System.Drawing.Size(570, 470);
            this.pnlProfileCard.TabIndex = 0;
            this.pnlProfileCard.Tag = "card";
            // 
            // pnlProfileBanner
            // 
            this.pnlProfileBanner.Controls.Add(this.lblBannerText);
            this.pnlProfileBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.pnlProfileBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlProfileBanner.Name = "pnlProfileBanner";
            this.pnlProfileBanner.Size = new System.Drawing.Size(570, 70);
            this.pnlProfileBanner.TabIndex = 0;
            // 
            // lblBannerText
            // 
            this.lblBannerText.AutoSize = true;
            this.lblBannerText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBannerText.ForeColor = System.Drawing.Color.White;
            this.lblBannerText.Location = new System.Drawing.Point(28, 22);
            this.lblBannerText.Name = "lblBannerText";
            this.lblBannerText.TabIndex = 0;
            this.lblBannerText.Text = "Kullanıcı Profili";
            // 
            // lblAvatar
            // 
            this.lblAvatar.AutoSize = false;
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Location = new System.Drawing.Point(28, 84);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(72, 72);
            this.lblAvatar.TabIndex = 1;
            this.lblAvatar.Tag = "badge";
            this.lblAvatar.Text = "A";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProfileName
            // 
            this.lblProfileName.AutoSize = true;
            this.lblProfileName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProfileName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblProfileName.Location = new System.Drawing.Point(114, 92);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.TabIndex = 2;
            this.lblProfileName.Text = "Admin";
            // 
            // lblProfileRole
            // 
            this.lblProfileRole.AutoSize = true;
            this.lblProfileRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProfileRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblProfileRole.Location = new System.Drawing.Point(116, 124);
            this.lblProfileRole.Name = "lblProfileRole";
            this.lblProfileRole.TabIndex = 3;
            this.lblProfileRole.Text = "Yönetici";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblUsername.Location = new System.Drawing.Point(28, 170);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 4;
            this.lblUsername.Text = "Kullanıcı Adı";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUsername.Location = new System.Drawing.Point(28, 192);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = true;
            this.txtUsername.Size = new System.Drawing.Size(240, 26);
            this.txtUsername.TabIndex = 5;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFullName.Location = new System.Drawing.Point(296, 170);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.TabIndex = 6;
            this.lblFullName.Text = "Ad Soyad";
            // 
            // txtFullName
            // 
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFullName.Location = new System.Drawing.Point(296, 192);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(246, 26);
            this.txtFullName.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEmail.Location = new System.Drawing.Point(28, 232);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "E-posta";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.Location = new System.Drawing.Point(28, 254);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(240, 26);
            this.txtEmail.TabIndex = 9;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblPhone.Location = new System.Drawing.Point(296, 232);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 10;
            this.lblPhone.Text = "Telefon";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPhone.Location = new System.Drawing.Point(296, 254);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(246, 26);
            this.txtPhone.TabIndex = 11;
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPasswordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPasswordTitle.Location = new System.Drawing.Point(28, 300);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.TabIndex = 12;
            this.lblPasswordTitle.Text = "⚿  Şifre Değiştir";
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblCurrentPassword.Location = new System.Drawing.Point(28, 330);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.TabIndex = 13;
            this.lblCurrentPassword.Text = "Mevcut Şifre";
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtCurrentPassword.Location = new System.Drawing.Point(28, 352);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(160, 26);
            this.txtCurrentPassword.TabIndex = 14;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNewPassword.Location = new System.Drawing.Point(204, 330);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.TabIndex = 15;
            this.lblNewPassword.Text = "Yeni Şifre";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtNewPassword.Location = new System.Drawing.Point(204, 352);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(160, 26);
            this.txtNewPassword.TabIndex = 16;
            this.txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPasswordRepeat
            // 
            this.lblNewPasswordRepeat.AutoSize = true;
            this.lblNewPasswordRepeat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNewPasswordRepeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNewPasswordRepeat.Location = new System.Drawing.Point(380, 330);
            this.lblNewPasswordRepeat.Name = "lblNewPasswordRepeat";
            this.lblNewPasswordRepeat.TabIndex = 17;
            this.lblNewPasswordRepeat.Text = "Yeni Şifre (Tekrar)";
            // 
            // txtNewPasswordRepeat
            // 
            this.txtNewPasswordRepeat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPasswordRepeat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtNewPasswordRepeat.Location = new System.Drawing.Point(380, 352);
            this.txtNewPasswordRepeat.Name = "txtNewPasswordRepeat";
            this.txtNewPasswordRepeat.Size = new System.Drawing.Size(162, 26);
            this.txtNewPasswordRepeat.TabIndex = 18;
            this.txtNewPasswordRepeat.UseSystemPasswordChar = true;
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSaveProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveProfile.FlatAppearance.BorderSize = 0;
            this.btnSaveProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSaveProfile.ForeColor = System.Drawing.Color.White;
            this.btnSaveProfile.Location = new System.Drawing.Point(28, 404);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(210, 42);
            this.btnSaveProfile.TabIndex = 19;
            this.btnSaveProfile.Text = "✔  Bilgilerimi Kaydet";
            this.btnSaveProfile.UseVisualStyleBackColor = false;
            this.btnSaveProfile.Click += new System.EventHandler(this.btnSaveProfile_Click);
            // 
            // pnlActivityCard
            // 
            this.pnlActivityCard.Controls.Add(this.flpActivity);
            this.pnlActivityCard.Controls.Add(this.lblActivityTitle);
            this.pnlActivityCard.BackColor = System.Drawing.Color.White;
            this.pnlActivityCard.Location = new System.Drawing.Point(590, 0);
            this.pnlActivityCard.Name = "pnlActivityCard";
            this.pnlActivityCard.Padding = new System.Windows.Forms.Padding(16, 12, 12, 12);
            this.pnlActivityCard.Size = new System.Drawing.Size(410, 470);
            this.pnlActivityCard.TabIndex = 1;
            this.pnlActivityCard.Tag = "card";
            // 
            // flpActivity
            // 
            this.flpActivity.AutoScroll = true;
            this.flpActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActivity.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpActivity.Location = new System.Drawing.Point(16, 48);
            this.flpActivity.Name = "flpActivity";
            this.flpActivity.Size = new System.Drawing.Size(382, 410);
            this.flpActivity.TabIndex = 0;
            this.flpActivity.WrapContents = false;
            // 
            // lblActivityTitle
            // 
            this.lblActivityTitle.AutoSize = false;
            this.lblActivityTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActivityTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblActivityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblActivityTitle.Location = new System.Drawing.Point(0, 0);
            this.lblActivityTitle.Name = "lblActivityTitle";
            this.lblActivityTitle.Size = new System.Drawing.Size(300, 36);
            this.lblActivityTitle.TabIndex = 1;
            this.lblActivityTitle.Text = "◷  Son Aktiviteler";
            this.lblActivityTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1020, 660);
            this.Controls.Add(this.pnlProfileCard);
            this.Controls.Add(this.pnlActivityCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmProfile";
            this.ShowInTaskbar = false;
            this.Text = "Profilim";
            this.Load += new System.EventHandler(this.FrmProfile_Load);
            this.pnlProfileCard.ResumeLayout(false);
            this.pnlProfileCard.PerformLayout();
            this.pnlProfileBanner.ResumeLayout(false);
            this.pnlProfileBanner.PerformLayout();
            this.pnlActivityCard.ResumeLayout(false);
            this.pnlActivityCard.PerformLayout();
            this.flpActivity.ResumeLayout(false);
            this.flpActivity.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlProfileCard;
        private System.Windows.Forms.Panel pnlProfileBanner;
        private System.Windows.Forms.Label lblBannerText;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.Label lblProfileRole;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewPasswordRepeat;
        private System.Windows.Forms.TextBox txtNewPasswordRepeat;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Panel pnlActivityCard;
        private System.Windows.Forms.FlowLayoutPanel flpActivity;
        private System.Windows.Forms.Label lblActivityTitle;
    }
}
