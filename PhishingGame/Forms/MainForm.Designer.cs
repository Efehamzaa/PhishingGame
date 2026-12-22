namespace PhishingGame.Forms
{
    partial class MainForm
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
            this.pnlHeader = new PhishingGame.Controls.ModernPanel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlLevel1 = new PhishingGame.Controls.ModernPanel();
            this.lblLevel1Name = new System.Windows.Forms.Label();
            this.lblLevel1Title = new System.Windows.Forms.Label();
            this.lblLevel1Info = new System.Windows.Forms.Label();
            this.btnLevel1 = new PhishingGame.Controls.RoundedButton();
            this.pnlLevel2 = new PhishingGame.Controls.ModernPanel();
            this.lblLevel2Name = new System.Windows.Forms.Label();
            this.lblLevel2Title = new System.Windows.Forms.Label();
            this.lblLevel2Info = new System.Windows.Forms.Label();
            this.btnLevel2 = new PhishingGame.Controls.RoundedButton();
            this.pnlLevel3 = new PhishingGame.Controls.ModernPanel();
            this.lblLevel3Name = new System.Windows.Forms.Label();
            this.lblLevel3Title = new System.Windows.Forms.Label();
            this.lblLevel3Info = new System.Windows.Forms.Label();
            this.btnLevel3 = new PhishingGame.Controls.RoundedButton();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLevel1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLevel2 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLevel3 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSound = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStats = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLeaderboard = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProfile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHowToPlay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblInfo);
            this.pnlHeader.Location = new System.Drawing.Point(0, 24);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(840, 110);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlHeader.SecondColor = System.Drawing.Color.FromArgb(147, 51, 234);
            //
            // lblWelcome
            //
            this.lblWelcome.Location = new System.Drawing.Point(28, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(780, 42);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Hoş geldin!";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.UseMnemonic = false;
            //
            // lblInfo
            //
            this.lblInfo.Location = new System.Drawing.Point(31, 64);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(780, 24);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "Mesajları incele, tuzakları yakala. Oynamak için bir seviye seç.";
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLevel1
            //
            this.pnlLevel1.Controls.Add(this.lblLevel1Name);
            this.pnlLevel1.Controls.Add(this.lblLevel1Title);
            this.pnlLevel1.Controls.Add(this.lblLevel1Info);
            this.pnlLevel1.Controls.Add(this.btnLevel1);
            this.pnlLevel1.Location = new System.Drawing.Point(25, 160);
            this.pnlLevel1.Name = "pnlLevel1";
            this.pnlLevel1.Size = new System.Drawing.Size(250, 260);
            this.pnlLevel1.TabIndex = 3;
            this.pnlLevel1.BackColor = System.Drawing.Color.White;
            this.pnlLevel1.Radius = 14;
            //
            // lblLevel1Name
            //
            this.lblLevel1Name.Location = new System.Drawing.Point(15, 20);
            this.lblLevel1Name.Name = "lblLevel1Name";
            this.lblLevel1Name.Size = new System.Drawing.Size(220, 24);
            this.lblLevel1Name.TabIndex = 4;
            this.lblLevel1Name.Text = "Başlangıç";
            this.lblLevel1Name.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel1Name.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblLevel1Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel1Title
            //
            this.lblLevel1Title.Location = new System.Drawing.Point(15, 46);
            this.lblLevel1Title.Name = "lblLevel1Title";
            this.lblLevel1Title.Size = new System.Drawing.Size(220, 44);
            this.lblLevel1Title.TabIndex = 5;
            this.lblLevel1Title.Text = "Seviye 1";
            this.lblLevel1Title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLevel1Title.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblLevel1Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel1Info
            //
            this.lblLevel1Info.Location = new System.Drawing.Point(15, 98);
            this.lblLevel1Info.Name = "lblLevel1Info";
            this.lblLevel1Info.Size = new System.Drawing.Size(220, 80);
            this.lblLevel1Info.TabIndex = 6;
            this.lblLevel1Info.Text = "Bariz tuzaklar";
            this.lblLevel1Info.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLevel1Info.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLevel1Info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLevel1
            //
            this.btnLevel1.Location = new System.Drawing.Point(25, 195);
            this.btnLevel1.Name = "btnLevel1";
            this.btnLevel1.Size = new System.Drawing.Size(200, 46);
            this.btnLevel1.TabIndex = 7;
            this.btnLevel1.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnLevel1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLevel1.ForeColor = System.Drawing.Color.White;
            this.btnLevel1.Text = "Oyna";
            this.btnLevel1.UseVisualStyleBackColor = false;
            this.btnLevel1.Click += new System.EventHandler(this.Level1_Click);
            //
            // pnlLevel2
            //
            this.pnlLevel2.Controls.Add(this.lblLevel2Name);
            this.pnlLevel2.Controls.Add(this.lblLevel2Title);
            this.pnlLevel2.Controls.Add(this.lblLevel2Info);
            this.pnlLevel2.Controls.Add(this.btnLevel2);
            this.pnlLevel2.Location = new System.Drawing.Point(295, 160);
            this.pnlLevel2.Name = "pnlLevel2";
            this.pnlLevel2.Size = new System.Drawing.Size(250, 260);
            this.pnlLevel2.TabIndex = 8;
            this.pnlLevel2.BackColor = System.Drawing.Color.White;
            this.pnlLevel2.Radius = 14;
            //
            // lblLevel2Name
            //
            this.lblLevel2Name.Location = new System.Drawing.Point(15, 20);
            this.lblLevel2Name.Name = "lblLevel2Name";
            this.lblLevel2Name.Size = new System.Drawing.Size(220, 24);
            this.lblLevel2Name.TabIndex = 9;
            this.lblLevel2Name.Text = "Dikkatli";
            this.lblLevel2Name.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel2Name.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblLevel2Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel2Title
            //
            this.lblLevel2Title.Location = new System.Drawing.Point(15, 46);
            this.lblLevel2Title.Name = "lblLevel2Title";
            this.lblLevel2Title.Size = new System.Drawing.Size(220, 44);
            this.lblLevel2Title.TabIndex = 10;
            this.lblLevel2Title.Text = "Seviye 2";
            this.lblLevel2Title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLevel2Title.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblLevel2Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel2Info
            //
            this.lblLevel2Info.Location = new System.Drawing.Point(15, 98);
            this.lblLevel2Info.Name = "lblLevel2Info";
            this.lblLevel2Info.Size = new System.Drawing.Size(220, 80);
            this.lblLevel2Info.TabIndex = 11;
            this.lblLevel2Info.Text = "İnce tuzaklar";
            this.lblLevel2Info.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLevel2Info.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLevel2Info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLevel2
            //
            this.btnLevel2.Location = new System.Drawing.Point(25, 195);
            this.btnLevel2.Name = "btnLevel2";
            this.btnLevel2.Size = new System.Drawing.Size(200, 46);
            this.btnLevel2.TabIndex = 12;
            this.btnLevel2.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnLevel2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLevel2.ForeColor = System.Drawing.Color.White;
            this.btnLevel2.Text = "Oyna";
            this.btnLevel2.UseVisualStyleBackColor = false;
            this.btnLevel2.Click += new System.EventHandler(this.Level2_Click);
            //
            // pnlLevel3
            //
            this.pnlLevel3.Controls.Add(this.lblLevel3Name);
            this.pnlLevel3.Controls.Add(this.lblLevel3Title);
            this.pnlLevel3.Controls.Add(this.lblLevel3Info);
            this.pnlLevel3.Controls.Add(this.btnLevel3);
            this.pnlLevel3.Location = new System.Drawing.Point(565, 160);
            this.pnlLevel3.Name = "pnlLevel3";
            this.pnlLevel3.Size = new System.Drawing.Size(250, 260);
            this.pnlLevel3.TabIndex = 13;
            this.pnlLevel3.BackColor = System.Drawing.Color.White;
            this.pnlLevel3.Radius = 14;
            //
            // lblLevel3Name
            //
            this.lblLevel3Name.Location = new System.Drawing.Point(15, 20);
            this.lblLevel3Name.Name = "lblLevel3Name";
            this.lblLevel3Name.Size = new System.Drawing.Size(220, 24);
            this.lblLevel3Name.TabIndex = 14;
            this.lblLevel3Name.Text = "Uzman";
            this.lblLevel3Name.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel3Name.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLevel3Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel3Title
            //
            this.lblLevel3Title.Location = new System.Drawing.Point(15, 46);
            this.lblLevel3Title.Name = "lblLevel3Title";
            this.lblLevel3Title.Size = new System.Drawing.Size(220, 44);
            this.lblLevel3Title.TabIndex = 15;
            this.lblLevel3Title.Text = "Seviye 3";
            this.lblLevel3Title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLevel3Title.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblLevel3Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLevel3Info
            //
            this.lblLevel3Info.Location = new System.Drawing.Point(15, 98);
            this.lblLevel3Info.Name = "lblLevel3Info";
            this.lblLevel3Info.Size = new System.Drawing.Size(220, 80);
            this.lblLevel3Info.TabIndex = 16;
            this.lblLevel3Info.Text = "Çok zor tuzaklar";
            this.lblLevel3Info.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLevel3Info.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLevel3Info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLevel3
            //
            this.btnLevel3.Location = new System.Drawing.Point(25, 195);
            this.btnLevel3.Name = "btnLevel3";
            this.btnLevel3.Size = new System.Drawing.Size(200, 46);
            this.btnLevel3.TabIndex = 17;
            this.btnLevel3.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLevel3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLevel3.ForeColor = System.Drawing.Color.White;
            this.btnLevel3.Text = "Oyna";
            this.btnLevel3.UseVisualStyleBackColor = false;
            this.btnLevel3.Click += new System.EventHandler(this.Level3_Click);
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuGame, this.mnuScores, this.mnuProfile, this.mnuHelp });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(840, 24);
            this.menuStrip.TabIndex = 18;
            this.menuStrip.Text = "menuStrip";
            this.menuStrip.BackColor = System.Drawing.Color.White;
            //
            // mnuGame
            //
            this.mnuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuLevel1, this.mnuLevel2, this.mnuLevel3, this.mnuSeparator, this.mnuSound, this.mnuLogout, this.mnuExit });
            this.mnuGame.Name = "mnuGame";
            this.mnuGame.Text = "Oyun";
            //
            // mnuLevel1
            //
            this.mnuLevel1.Name = "mnuLevel1";
            this.mnuLevel1.Text = "Seviye 1";
            this.mnuLevel1.Click += new System.EventHandler(this.Level1_Click);
            //
            // mnuLevel2
            //
            this.mnuLevel2.Name = "mnuLevel2";
            this.mnuLevel2.Text = "Seviye 2";
            this.mnuLevel2.Click += new System.EventHandler(this.Level2_Click);
            //
            // mnuLevel3
            //
            this.mnuLevel3.Name = "mnuLevel3";
            this.mnuLevel3.Text = "Seviye 3";
            this.mnuLevel3.Click += new System.EventHandler(this.Level3_Click);
            //
            // mnuSeparator
            //
            this.mnuSeparator.Name = "mnuSeparator";
            //
            // mnuSound
            //
            this.mnuSound.Name = "mnuSound";
            this.mnuSound.Text = "Sesler";
            this.mnuSound.Click += new System.EventHandler(this.mnuSound_Click);
            //
            // mnuLogout
            //
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Text = "Oturumu Kapat";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            //
            // mnuExit
            //
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "Çıkış";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            //
            // mnuScores
            //
            this.mnuScores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuStats, this.mnuLeaderboard });
            this.mnuScores.Name = "mnuScores";
            this.mnuScores.Text = "Skorlar";
            //
            // mnuStats
            //
            this.mnuStats.Name = "mnuStats";
            this.mnuStats.Text = "İstatistiklerim";
            this.mnuStats.Click += new System.EventHandler(this.mnuStats_Click);
            //
            // mnuLeaderboard
            //
            this.mnuLeaderboard.Name = "mnuLeaderboard";
            this.mnuLeaderboard.Text = "Liderlik Tablosu";
            this.mnuLeaderboard.Click += new System.EventHandler(this.mnuLeaderboard_Click);
            //
            // mnuProfile
            //
            this.mnuProfile.Name = "mnuProfile";
            this.mnuProfile.Text = "Profil";
            this.mnuProfile.Click += new System.EventHandler(this.mnuProfile_Click);
            //
            // mnuHelp
            //
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHowToPlay, this.mnuAbout });
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Text = "Yardım";
            //
            // mnuHowToPlay
            //
            this.mnuHowToPlay.Name = "mnuHowToPlay";
            this.mnuHowToPlay.Text = "Nasıl Oynanır";
            this.mnuHowToPlay.Click += new System.EventHandler(this.mnuHowToPlay_Click);
            //
            // mnuAbout
            //
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Text = "Hakkında";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(840, 445);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlLevel1);
            this.Controls.Add(this.pnlLevel2);
            this.Controls.Add(this.pnlLevel3);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Phishing Avcısı";
            this.MainMenuStrip = this.menuStrip;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PhishingGame.Controls.ModernPanel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblInfo;
        private PhishingGame.Controls.ModernPanel pnlLevel1;
        private System.Windows.Forms.Label lblLevel1Name;
        private System.Windows.Forms.Label lblLevel1Title;
        private System.Windows.Forms.Label lblLevel1Info;
        private PhishingGame.Controls.RoundedButton btnLevel1;
        private PhishingGame.Controls.ModernPanel pnlLevel2;
        private System.Windows.Forms.Label lblLevel2Name;
        private System.Windows.Forms.Label lblLevel2Title;
        private System.Windows.Forms.Label lblLevel2Info;
        private PhishingGame.Controls.RoundedButton btnLevel2;
        private PhishingGame.Controls.ModernPanel pnlLevel3;
        private System.Windows.Forms.Label lblLevel3Name;
        private System.Windows.Forms.Label lblLevel3Title;
        private System.Windows.Forms.Label lblLevel3Info;
        private PhishingGame.Controls.RoundedButton btnLevel3;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuGame;
        private System.Windows.Forms.ToolStripMenuItem mnuLevel1;
        private System.Windows.Forms.ToolStripMenuItem mnuLevel2;
        private System.Windows.Forms.ToolStripMenuItem mnuLevel3;
        private System.Windows.Forms.ToolStripSeparator mnuSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuSound;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuScores;
        private System.Windows.Forms.ToolStripMenuItem mnuStats;
        private System.Windows.Forms.ToolStripMenuItem mnuLeaderboard;
        private System.Windows.Forms.ToolStripMenuItem mnuProfile;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuHowToPlay;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
    }
}
