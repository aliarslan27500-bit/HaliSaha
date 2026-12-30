using System;
using System.Windows.Forms;
using HaliSahaYonetim.Controls;
using HaliSahaYonetim.Data;
using HaliSahaYonetim.Helpers;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Forms
{
    /// <summary>
    /// GİRİŞ EKRANI
    /// Solda marka alanı (kod ile çizilmiş halı saha görseli), sağda giriş formu.
    /// Başarılı girişte FrmMain açılır; FrmMain'den "Çıkış" yapılınca bu ekran tekrar görünür.
    /// </summary>
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            UiHelper.SetPlaceholder(txtUsername, "Kullanıcı adınızı girin");
            UiHelper.SetPlaceholder(txtPassword, "Şifrenizi girin");
            txtUsername.Select();
        }

        /// <summary>Sol taraftaki halı saha çizimi.</summary>
        private void pnlPitchArt_Paint(object sender, PaintEventArgs e)
        {
            FieldCard.DrawPitch(e.Graphics, pnlPitchArt.ClientRectangle, false);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim().Length == 0 || txtPassword.Text.Length == 0)
            {
                lblError.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return;
            }

            AppUser user = DataService.Login(txtUsername.Text, txtPassword.Text);
            if (user == null)
            {
                lblError.Text = "Kullanıcı adı veya şifre hatalı.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            lblError.Text = string.Empty;
            FrmMain main = new FrmMain();
            main.FormClosed += Main_FormClosed;
            Hide();
            main.Show();
        }

        /// <summary>
        /// Ana form kapanınca: "Çıkış" ile kapandıysa giriş ekranına dön,
        /// pencere X ile kapandıysa uygulamayı kapat.
        /// </summary>
        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (DataService.CurrentUser != null)
            {
                Close();
                return;
            }

            if (!chkRemember.Checked) txtUsername.Clear();
            txtPassword.Clear();
            Show();
            txtPassword.Focus();
        }

        private void lblForgotPassword_Click(object sender, EventArgs e)
        {
            UiHelper.ShowInfo("Şifre sıfırlama işlemini işletme yöneticisi yapar. Lütfen yöneticinize başvurun.\n\nDemo giriş: admin / admin123");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
