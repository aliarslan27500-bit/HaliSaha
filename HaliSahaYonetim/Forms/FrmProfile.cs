using System;
using System.Linq;
using System.Windows.Forms;
using HaliSahaYonetim.Controls;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// PROFİLİM (sağ üstteki profil menüsünden açılır)
    /// Kullanıcı bilgileri, şifre değiştirme ve son aktiviteler.
    /// </summary>
    public partial class FrmProfile : Form
    {
        public FrmProfile()
        {
            InitializeComponent();
        }

        private void FrmProfile_Load(object sender, EventArgs e)
        {
            AppUser user = DataService.CurrentUser;
            if (user != null)
            {
                lblAvatar.Text = user.FullName.Substring(0, 1).ToUpper();
                lblProfileName.Text = user.FullName;
                lblProfileRole.Text = user.Role + "  •  " + DataService.GetSettings().BusinessName;
                txtUsername.Text = user.Username;
                txtFullName.Text = user.FullName;
                txtEmail.Text = user.Email;
                txtPhone.Text = user.Phone;
            }

            int width = flpActivity.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            foreach (Notification n in DataService.GetNotifications().Take(8))
                flpActivity.Controls.Add(new NotificationItem(n, width));
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            AppUser user = DataService.CurrentUser;
            if (user == null) return;

            if (txtFullName.Text.Trim().Length < 2)
            {
                UiHelper.ShowWarning("Ad soyad boş bırakılamaz.");
                return;
            }

            // Şifre değiştirilmek isteniyorsa kontrol et
            if (txtNewPassword.Text.Length > 0)
            {
                if (txtCurrentPassword.Text != user.Password)
                {
                    UiHelper.ShowWarning("Mevcut şifre hatalı.");
                    return;
                }
                if (txtNewPassword.Text.Length < 4 || txtNewPassword.Text != txtNewPasswordRepeat.Text)
                {
                    UiHelper.ShowWarning("Yeni şifre en az 4 karakter olmalı ve tekrarı ile aynı olmalıdır.");
                    return;
                }
                user.Password = txtNewPassword.Text;
            }

            user.FullName = txtFullName.Text.Trim();
            user.Email = txtEmail.Text.Trim();
            user.Phone = txtPhone.Text.Trim();
            DataService.SaveUser(user);

            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtNewPasswordRepeat.Clear();
            lblProfileName.Text = user.FullName;
            lblAvatar.Text = user.FullName.Substring(0, 1).ToUpper();
            PageNavigator.RefreshHeader();   // sağ üstteki isim de güncellensin
            UiHelper.ShowInfo("Profil bilgileriniz güncellendi.");
        }
    }
}
