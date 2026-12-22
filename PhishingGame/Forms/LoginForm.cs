using System;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            LoadRememberedUser();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            string username = txtLoginUser.Text.Trim();
            string password = txtLoginPassword.Text;

            if (username == "") errorProvider.SetError(txtLoginUser, "Kullanıcı adını yazın.");
            if (password == "") errorProvider.SetError(txtLoginPassword, "Şifreyi yazın.");
            if (username == "" || password == "") return;

            User user;
            try
            {
                user = UserRepository.Login(username, password);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
                return;
            }

            if (user == null)
            {
                // Hangi alanın yanlış olduğu bilerek söylenmez
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş yapılamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLoginPassword.Clear();
                txtLoginPassword.Focus();
                return;
            }

            // "Beni hatırla" için yalnızca kullanıcı adı saklanır, şifre asla
            AppSettings.LastUser = chkRemember.Checked ? user.Username : "";
            AppSettings.Save();
            OpenMainForm(user);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            string username = txtRegisterUser.Text.Trim();
            string password = txtRegisterPassword.Text;
            bool valid = true;

            if (username.Length < 3)
            {
                errorProvider.SetError(txtRegisterUser, "Kullanıcı adı en az 3 karakter olmalı.");
                valid = false;
            }
            if (password.Length < 6)
            {
                errorProvider.SetError(txtRegisterPassword, "Şifre en az 6 karakter olmalı.");
                valid = false;
            }
            if (password != txtRegisterPassword2.Text)
            {
                errorProvider.SetError(txtRegisterPassword2, "Şifreler eşleşmiyor.");
                valid = false;
            }
            if (!valid) return;

            try
            {
                if (!UserRepository.Register(username, password))
                {
                    errorProvider.SetError(txtRegisterUser, "Bu kullanıcı adı alınmış.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
                return;
            }

            MessageBox.Show("Kayıt tamamlandı. Şimdi giriş yapabilirsiniz.", "Kayıt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtRegisterUser.Clear();
            txtRegisterPassword.Clear();
            txtRegisterPassword2.Clear();
            tabControl.SelectedTab = tabLogin;
            txtLoginUser.Text = username;
            txtLoginPassword.Focus();
        }

        // Ana formu açar. Oturum kapatılırsa giriş ekranına dönülür, yoksa program biter.
        private void OpenMainForm(User user)
        {
            txtLoginPassword.Clear();
            Hide();
            DialogResult result;
            using (var main = new MainForm(user))
                result = main.ShowDialog();

            if (result == DialogResult.Retry)
            {
                LoadRememberedUser();
                Show();
                Activate();
            }
            else
            {
                Close();
            }
        }

        // Enter tuşu açık olan sekmenin butonunu çalıştırır
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.Clear();
            AcceptButton = tabControl.SelectedTab == tabLogin ? btnLogin : btnRegister;
        }

        private void LoadRememberedUser()
        {
            txtLoginUser.Text = AppSettings.LastUser;
            chkRemember.Checked = AppSettings.LastUser != "";
        }

        private void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show("Veritabanı işlemi yapılamadı:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
