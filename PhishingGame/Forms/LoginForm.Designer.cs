namespace PhishingGame.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        /// <param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new PhishingGame.Controls.ModernPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.tabRegister = new System.Windows.Forms.TabPage();
            this.lblLoginUser = new System.Windows.Forms.Label();
            this.txtLoginUser = new System.Windows.Forms.TextBox();
            this.lblLoginPassword = new System.Windows.Forms.Label();
            this.txtLoginPassword = new System.Windows.Forms.TextBox();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.btnLogin = new PhishingGame.Controls.RoundedButton();
            this.lblRegisterUser = new System.Windows.Forms.Label();
            this.txtRegisterUser = new System.Windows.Forms.TextBox();
            this.lblRegisterPassword = new System.Windows.Forms.Label();
            this.txtRegisterPassword = new System.Windows.Forms.TextBox();
            this.lblRegisterPassword2 = new System.Windows.Forms.Label();
            this.txtRegisterPassword2 = new System.Windows.Forms.TextBox();
            this.btnRegister = new PhishingGame.Controls.RoundedButton();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl.SuspendLayout();
            this.tabLogin.SuspendLayout();
            this.tabRegister.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(440, 110);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlHeader.SecondColor = System.Drawing.Color.FromArgb(147, 51, 234);
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(0, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 42);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Phishing Avcısı";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Location = new System.Drawing.Point(0, 66);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(440, 24);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Tuzağı fark et, avlanan değil avcı ol!";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabLogin);
            this.tabControl.Controls.Add(this.tabRegister);
            this.tabControl.Location = new System.Drawing.Point(25, 130);
            this.tabControl.Name = "tabControl";
            this.tabControl.Size = new System.Drawing.Size(390, 320);
            this.tabControl.TabIndex = 3;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            //
            // tabLogin
            //
            this.tabLogin.Controls.Add(this.lblLoginUser);
            this.tabLogin.Controls.Add(this.txtLoginUser);
            this.tabLogin.Controls.Add(this.lblLoginPassword);
            this.tabLogin.Controls.Add(this.txtLoginPassword);
            this.tabLogin.Controls.Add(this.chkRemember);
            this.tabLogin.Controls.Add(this.btnLogin);
            this.tabLogin.Location = new System.Drawing.Point(4, 26);
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Size = new System.Drawing.Size(382, 290);
            this.tabLogin.TabIndex = 4;
            this.tabLogin.Text = "Giriş";
            this.tabLogin.BackColor = System.Drawing.Color.White;
            //
            // tabRegister
            //
            this.tabRegister.Controls.Add(this.lblRegisterUser);
            this.tabRegister.Controls.Add(this.txtRegisterUser);
            this.tabRegister.Controls.Add(this.lblRegisterPassword);
            this.tabRegister.Controls.Add(this.txtRegisterPassword);
            this.tabRegister.Controls.Add(this.lblRegisterPassword2);
            this.tabRegister.Controls.Add(this.txtRegisterPassword2);
            this.tabRegister.Controls.Add(this.btnRegister);
            this.tabRegister.Location = new System.Drawing.Point(4, 26);
            this.tabRegister.Name = "tabRegister";
            this.tabRegister.Size = new System.Drawing.Size(382, 290);
            this.tabRegister.TabIndex = 5;
            this.tabRegister.Text = "Kayıt";
            this.tabRegister.BackColor = System.Drawing.Color.White;
            //
            // lblLoginUser
            //
            this.lblLoginUser.Location = new System.Drawing.Point(38, 22);
            this.lblLoginUser.Name = "lblLoginUser";
            this.lblLoginUser.Size = new System.Drawing.Size(300, 20);
            this.lblLoginUser.TabIndex = 6;
            this.lblLoginUser.Text = "Kullanıcı adı";
            this.lblLoginUser.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // txtLoginUser
            //
            this.txtLoginUser.Location = new System.Drawing.Point(40, 45);
            this.txtLoginUser.Name = "txtLoginUser";
            this.txtLoginUser.Size = new System.Drawing.Size(300, 27);
            this.txtLoginUser.TabIndex = 7;
            this.txtLoginUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLoginUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoginUser.MaxLength = 20;
            //
            // lblLoginPassword
            //
            this.lblLoginPassword.Location = new System.Drawing.Point(38, 85);
            this.lblLoginPassword.Name = "lblLoginPassword";
            this.lblLoginPassword.Size = new System.Drawing.Size(300, 20);
            this.lblLoginPassword.TabIndex = 8;
            this.lblLoginPassword.Text = "Şifre";
            this.lblLoginPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // txtLoginPassword
            //
            this.txtLoginPassword.Location = new System.Drawing.Point(40, 108);
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.Size = new System.Drawing.Size(300, 27);
            this.txtLoginPassword.TabIndex = 9;
            this.txtLoginPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLoginPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoginPassword.UseSystemPasswordChar = true;
            //
            // chkRemember
            //
            this.chkRemember.Location = new System.Drawing.Point(40, 148);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.Size = new System.Drawing.Size(300, 24);
            this.chkRemember.TabIndex = 10;
            this.chkRemember.Text = "Beni hatırla";
            this.chkRemember.UseVisualStyleBackColor = true;
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(40, 192);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(300, 46);
            this.btnLogin.TabIndex = 11;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Text = "Giriş Yap";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // lblRegisterUser
            //
            this.lblRegisterUser.Location = new System.Drawing.Point(38, 12);
            this.lblRegisterUser.Name = "lblRegisterUser";
            this.lblRegisterUser.Size = new System.Drawing.Size(300, 20);
            this.lblRegisterUser.TabIndex = 12;
            this.lblRegisterUser.Text = "Kullanıcı adı (en az 3, büyük/küçük harf ayrı)";
            this.lblRegisterUser.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // txtRegisterUser
            //
            this.txtRegisterUser.Location = new System.Drawing.Point(40, 35);
            this.txtRegisterUser.Name = "txtRegisterUser";
            this.txtRegisterUser.Size = new System.Drawing.Size(300, 27);
            this.txtRegisterUser.TabIndex = 13;
            this.txtRegisterUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRegisterUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegisterUser.MaxLength = 20;
            //
            // lblRegisterPassword
            //
            this.lblRegisterPassword.Location = new System.Drawing.Point(38, 72);
            this.lblRegisterPassword.Name = "lblRegisterPassword";
            this.lblRegisterPassword.Size = new System.Drawing.Size(300, 20);
            this.lblRegisterPassword.TabIndex = 14;
            this.lblRegisterPassword.Text = "Şifre (en az 6 karakter)";
            this.lblRegisterPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // txtRegisterPassword
            //
            this.txtRegisterPassword.Location = new System.Drawing.Point(40, 95);
            this.txtRegisterPassword.Name = "txtRegisterPassword";
            this.txtRegisterPassword.Size = new System.Drawing.Size(300, 27);
            this.txtRegisterPassword.TabIndex = 15;
            this.txtRegisterPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRegisterPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegisterPassword.UseSystemPasswordChar = true;
            //
            // lblRegisterPassword2
            //
            this.lblRegisterPassword2.Location = new System.Drawing.Point(38, 132);
            this.lblRegisterPassword2.Name = "lblRegisterPassword2";
            this.lblRegisterPassword2.Size = new System.Drawing.Size(300, 20);
            this.lblRegisterPassword2.TabIndex = 16;
            this.lblRegisterPassword2.Text = "Şifre (tekrar)";
            this.lblRegisterPassword2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // txtRegisterPassword2
            //
            this.txtRegisterPassword2.Location = new System.Drawing.Point(40, 155);
            this.txtRegisterPassword2.Name = "txtRegisterPassword2";
            this.txtRegisterPassword2.Size = new System.Drawing.Size(300, 27);
            this.txtRegisterPassword2.TabIndex = 17;
            this.txtRegisterPassword2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRegisterPassword2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegisterPassword2.UseSystemPasswordChar = true;
            //
            // btnRegister
            //
            this.btnRegister.Location = new System.Drawing.Point(40, 205);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(300, 46);
            this.btnRegister.TabIndex = 18;
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // errorProvider
            //
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // LoginForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(440, 470);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.Text = "Phishing Avcısı - Giriş";
            this.AcceptButton = this.btnLogin;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.tabControl.ResumeLayout(false);
            this.tabControl.PerformLayout();
            this.tabLogin.ResumeLayout(false);
            this.tabLogin.PerformLayout();
            this.tabRegister.ResumeLayout(false);
            this.tabRegister.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PhishingGame.Controls.ModernPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabRegister;
        private System.Windows.Forms.Label lblLoginUser;
        private System.Windows.Forms.TextBox txtLoginUser;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.CheckBox chkRemember;
        private PhishingGame.Controls.RoundedButton btnLogin;
        private System.Windows.Forms.Label lblRegisterUser;
        private System.Windows.Forms.TextBox txtRegisterUser;
        private System.Windows.Forms.Label lblRegisterPassword;
        private System.Windows.Forms.TextBox txtRegisterPassword;
        private System.Windows.Forms.Label lblRegisterPassword2;
        private System.Windows.Forms.TextBox txtRegisterPassword2;
        private PhishingGame.Controls.RoundedButton btnRegister;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
