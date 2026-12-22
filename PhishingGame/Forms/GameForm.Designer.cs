namespace PhishingGame.Forms
{
    partial class GameForm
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
            this.pnlPause = new PhishingGame.Controls.ModernPanel();
            this.lblPauseTitle = new System.Windows.Forms.Label();
            this.lblPauseInfo = new System.Windows.Forms.Label();
            this.btnResume = new PhishingGame.Controls.RoundedButton();
            this.pnlStatus = new PhishingGame.Controls.ModernPanel();
            this.lblQuestionNo = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.picLife1 = new System.Windows.Forms.PictureBox();
            this.picLife2 = new System.Windows.Forms.PictureBox();
            this.picLife3 = new System.Windows.Forms.PictureBox();
            this.picCategory = new System.Windows.Forms.PictureBox();
            this.picFeedback = new System.Windows.Forms.PictureBox();
            this.lblCombo = new System.Windows.Forms.Label();
            this.progressTime = new PhishingGame.Controls.TimeBar();
            this.lblTime = new System.Windows.Forms.Label();
            this.pnlCard = new PhishingGame.Controls.ModernPanel();
            this.pnlCategory = new PhishingGame.Controls.ModernPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblSender = new System.Windows.Forms.Label();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.btnSafe = new PhishingGame.Controls.RoundedButton();
            this.btnTrap = new PhishingGame.Controls.RoundedButton();
            this.pnlFeedback = new PhishingGame.Controls.ModernPanel();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.btnPause = new PhishingGame.Controls.RoundedButton();
            this.btnHint = new PhishingGame.Controls.RoundedButton();
            this.btnQuit = new PhishingGame.Controls.RoundedButton();
            this.btnNext = new PhishingGame.Controls.RoundedButton();
            this.timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picLife1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLife2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLife3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeedback)).BeginInit();
            this.SuspendLayout();
            //
            // pnlPause
            //
            this.pnlPause.Controls.Add(this.lblPauseTitle);
            this.pnlPause.Controls.Add(this.lblPauseInfo);
            this.pnlPause.Controls.Add(this.btnResume);
            this.pnlPause.Location = new System.Drawing.Point(24, 118);
            this.pnlPause.Name = "pnlPause";
            this.pnlPause.Size = new System.Drawing.Size(712, 432);
            this.pnlPause.TabIndex = 0;
            this.pnlPause.BackColor = System.Drawing.Color.White;
            this.pnlPause.Radius = 14;
            this.pnlPause.Visible = false;
            //
            // lblPauseTitle
            //
            this.lblPauseTitle.Location = new System.Drawing.Point(20, 110);
            this.lblPauseTitle.Name = "lblPauseTitle";
            this.lblPauseTitle.Size = new System.Drawing.Size(672, 50);
            this.lblPauseTitle.TabIndex = 1;
            this.lblPauseTitle.Text = "Oyun duraklatıldı";
            this.lblPauseTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPauseTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPauseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblPauseInfo
            //
            this.lblPauseInfo.Location = new System.Drawing.Point(20, 165);
            this.lblPauseInfo.Name = "lblPauseInfo";
            this.lblPauseInfo.Size = new System.Drawing.Size(672, 50);
            this.lblPauseInfo.TabIndex = 2;
            this.lblPauseInfo.Text = "Süre durdu, mesaj gizlendi. Her duraklatma 1 saniye götürür.";
            this.lblPauseInfo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPauseInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPauseInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnResume
            //
            this.btnResume.Location = new System.Drawing.Point(256, 235);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(200, 50);
            this.btnResume.TabIndex = 3;
            this.btnResume.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnResume.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResume.ForeColor = System.Drawing.Color.White;
            this.btnResume.Text = "Devam Et (P)";
            this.btnResume.UseVisualStyleBackColor = false;
            this.btnResume.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnResume.Click += new System.EventHandler(this.btnResume_Click);
            //
            // pnlStatus
            //
            this.pnlStatus.Controls.Add(this.lblQuestionNo);
            this.pnlStatus.Controls.Add(this.lblScore);
            this.pnlStatus.Controls.Add(this.picLife1);
            this.pnlStatus.Controls.Add(this.picLife2);
            this.pnlStatus.Controls.Add(this.picLife3);
            this.pnlStatus.Controls.Add(this.lblCombo);
            this.pnlStatus.Location = new System.Drawing.Point(0, 0);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(760, 70);
            this.pnlStatus.TabIndex = 4;
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlStatus.SecondColor = System.Drawing.Color.FromArgb(147, 51, 234);
            //
            // lblQuestionNo
            //
            this.lblQuestionNo.Location = new System.Drawing.Point(15, 18);
            this.lblQuestionNo.Name = "lblQuestionNo";
            this.lblQuestionNo.Size = new System.Drawing.Size(175, 34);
            this.lblQuestionNo.TabIndex = 5;
            this.lblQuestionNo.Text = "Soru 1 / 12";
            this.lblQuestionNo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblQuestionNo.ForeColor = System.Drawing.Color.White;
            this.lblQuestionNo.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblScore
            //
            this.lblScore.Location = new System.Drawing.Point(200, 18);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(175, 34);
            this.lblScore.TabIndex = 6;
            this.lblScore.Text = "Puan: 0";
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picLife1
            //
            this.picLife1.BackColor = System.Drawing.Color.Transparent;
            this.picLife1.Location = new System.Drawing.Point(420, 20);
            this.picLife1.Name = "picLife1";
            this.picLife1.Size = new System.Drawing.Size(30, 30);
            this.picLife1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLife1.TabStop = false;
            //
            // picLife2
            //
            this.picLife2.BackColor = System.Drawing.Color.Transparent;
            this.picLife2.Location = new System.Drawing.Point(457, 20);
            this.picLife2.Name = "picLife2";
            this.picLife2.Size = new System.Drawing.Size(30, 30);
            this.picLife2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLife2.TabStop = false;
            //
            // picLife3
            //
            this.picLife3.BackColor = System.Drawing.Color.Transparent;
            this.picLife3.Location = new System.Drawing.Point(494, 20);
            this.picLife3.Name = "picLife3";
            this.picLife3.Size = new System.Drawing.Size(30, 30);
            this.picLife3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLife3.TabStop = false;
            //
            // lblCombo
            //
            this.lblCombo.Location = new System.Drawing.Point(570, 18);
            this.lblCombo.Name = "lblCombo";
            this.lblCombo.Size = new System.Drawing.Size(175, 34);
            this.lblCombo.TabIndex = 8;
            this.lblCombo.Text = "Kombo: 0";
            this.lblCombo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCombo.ForeColor = System.Drawing.Color.White;
            this.lblCombo.BackColor = System.Drawing.Color.Transparent;
            this.lblCombo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // progressTime
            //
            this.progressTime.Location = new System.Drawing.Point(24, 90);
            this.progressTime.Name = "progressTime";
            this.progressTime.Size = new System.Drawing.Size(630, 12);
            this.progressTime.TabIndex = 9;
            //
            // lblTime
            //
            this.lblTime.Location = new System.Drawing.Point(664, 80);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(72, 32);
            this.lblTime.TabIndex = 10;
            this.lblTime.Text = "20 sn";
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlCard
            //
            this.pnlCard.Controls.Add(this.picCategory);
            this.pnlCard.Controls.Add(this.pnlCategory);
            this.pnlCard.Controls.Add(this.lblSender);
            this.pnlCard.Controls.Add(this.txtContent);
            this.pnlCard.Location = new System.Drawing.Point(24, 118);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(712, 240);
            this.pnlCard.TabIndex = 11;
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Radius = 14;
            //
            // picCategory
            //
            this.picCategory.Location = new System.Drawing.Point(20, 10);
            this.picCategory.Name = "picCategory";
            this.picCategory.Size = new System.Drawing.Size(46, 46);
            this.picCategory.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCategory.TabStop = false;
            //
            // pnlCategory
            //
            this.pnlCategory.Controls.Add(this.lblCategory);
            this.pnlCategory.Location = new System.Drawing.Point(78, 18);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.Size = new System.Drawing.Size(90, 30);
            this.pnlCategory.TabIndex = 12;
            this.pnlCategory.BackColor = System.Drawing.Color.White;
            this.pnlCategory.Radius = 14;
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            //
            // lblCategory
            //
            this.lblCategory.Location = new System.Drawing.Point(5, 3);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(80, 24);
            this.lblCategory.TabIndex = 13;
            this.lblCategory.Text = "E-posta";
            this.lblCategory.ForeColor = System.Drawing.Color.White;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSender
            //
            this.lblSender.Location = new System.Drawing.Point(180, 18);
            this.lblSender.Name = "lblSender";
            this.lblSender.Size = new System.Drawing.Size(512, 30);
            this.lblSender.TabIndex = 14;
            this.lblSender.Text = "Gönderen / Kaynak:";
            this.lblSender.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSender.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSender.UseMnemonic = false;
            //
            // txtContent
            //
            this.txtContent.Location = new System.Drawing.Point(24, 65);
            this.txtContent.Name = "txtContent";
            this.txtContent.Size = new System.Drawing.Size(664, 160);
            this.txtContent.TabIndex = 15;
            this.txtContent.BackColor = System.Drawing.Color.White;
            this.txtContent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtContent.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtContent.Multiline = true;
            this.txtContent.ReadOnly = true;
            //
            // btnSafe
            //
            this.btnSafe.Location = new System.Drawing.Point(24, 374);
            this.btnSafe.Name = "btnSafe";
            this.btnSafe.Size = new System.Drawing.Size(348, 58);
            this.btnSafe.TabIndex = 16;
            this.btnSafe.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSafe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSafe.ForeColor = System.Drawing.Color.White;
            this.btnSafe.Text = "Güvenli (G)";
            this.btnSafe.UseVisualStyleBackColor = false;
            this.btnSafe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSafe.Click += new System.EventHandler(this.btnSafe_Click);
            //
            // btnTrap
            //
            this.btnTrap.Location = new System.Drawing.Point(388, 374);
            this.btnTrap.Name = "btnTrap";
            this.btnTrap.Size = new System.Drawing.Size(348, 58);
            this.btnTrap.TabIndex = 17;
            this.btnTrap.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnTrap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTrap.ForeColor = System.Drawing.Color.White;
            this.btnTrap.Text = "Tuzak (T)";
            this.btnTrap.UseVisualStyleBackColor = false;
            this.btnTrap.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnTrap.Click += new System.EventHandler(this.btnTrap_Click);
            //
            // pnlFeedback
            //
            this.pnlFeedback.Controls.Add(this.picFeedback);
            this.pnlFeedback.Controls.Add(this.lblFeedback);
            this.pnlFeedback.Controls.Add(this.lblExplanation);
            this.pnlFeedback.Location = new System.Drawing.Point(24, 448);
            this.pnlFeedback.Name = "pnlFeedback";
            this.pnlFeedback.Size = new System.Drawing.Size(712, 102);
            this.pnlFeedback.TabIndex = 18;
            this.pnlFeedback.BackColor = System.Drawing.Color.White;
            this.pnlFeedback.Radius = 14;
            this.pnlFeedback.Visible = false;
            //
            // picFeedback
            //
            this.picFeedback.Location = new System.Drawing.Point(16, 25);
            this.picFeedback.Name = "picFeedback";
            this.picFeedback.Size = new System.Drawing.Size(52, 52);
            this.picFeedback.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFeedback.TabStop = false;
            //
            // lblFeedback
            //
            this.lblFeedback.Location = new System.Drawing.Point(80, 12);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(616, 28);
            this.lblFeedback.TabIndex = 19;
            this.lblFeedback.Text = "Doğru!";
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            //
            // lblExplanation
            //
            this.lblExplanation.Location = new System.Drawing.Point(80, 43);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(616, 50);
            this.lblExplanation.TabIndex = 20;
            this.lblExplanation.Text = "Açıklama";
            this.lblExplanation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExplanation.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblExplanation.UseMnemonic = false;
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(24, 566);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(140, 44);
            this.btnPause.TabIndex = 21;
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Text = "Duraklat (P)";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // btnHint
            //
            this.btnHint.Location = new System.Drawing.Point(174, 566);
            this.btnHint.Name = "btnHint";
            this.btnHint.Size = new System.Drawing.Size(130, 44);
            this.btnHint.TabIndex = 22;
            this.btnHint.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnHint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHint.ForeColor = System.Drawing.Color.White;
            this.btnHint.Text = "İpucu (I)";
            this.btnHint.UseVisualStyleBackColor = false;
            this.btnHint.Click += new System.EventHandler(this.btnHint_Click);
            //
            // btnQuit
            //
            this.btnQuit.Location = new System.Drawing.Point(314, 566);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(100, 44);
            this.btnQuit.TabIndex = 23;
            this.btnQuit.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnQuit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.White;
            this.btnQuit.Text = "Çık";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            //
            // btnNext
            //
            this.btnNext.Location = new System.Drawing.Point(556, 566);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(180, 44);
            this.btnNext.TabIndex = 24;
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Text = "İleri (Enter)";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // timer
            //
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            //
            // GameForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(760, 628);
            this.Controls.Add(this.pnlPause);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.progressTime);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.btnSafe);
            this.Controls.Add(this.btnTrap);
            this.Controls.Add(this.pnlFeedback);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnHint);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnNext);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.Text = "Phishing Avcısı";
            this.AcceptButton = this.btnNext;
            this.KeyPreview = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GameForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyDown);
            this.Shown += new System.EventHandler(this.GameForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.picLife1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLife2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLife3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeedback)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PhishingGame.Controls.ModernPanel pnlPause;
        private System.Windows.Forms.Label lblPauseTitle;
        private System.Windows.Forms.Label lblPauseInfo;
        private PhishingGame.Controls.RoundedButton btnResume;
        private PhishingGame.Controls.ModernPanel pnlStatus;
        private System.Windows.Forms.Label lblQuestionNo;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.PictureBox picLife1;
        private System.Windows.Forms.PictureBox picLife2;
        private System.Windows.Forms.PictureBox picLife3;
        private System.Windows.Forms.PictureBox picCategory;
        private System.Windows.Forms.PictureBox picFeedback;
        private System.Windows.Forms.Label lblCombo;
        private PhishingGame.Controls.TimeBar progressTime;
        private System.Windows.Forms.Label lblTime;
        private PhishingGame.Controls.ModernPanel pnlCard;
        private PhishingGame.Controls.ModernPanel pnlCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.TextBox txtContent;
        private PhishingGame.Controls.RoundedButton btnSafe;
        private PhishingGame.Controls.RoundedButton btnTrap;
        private PhishingGame.Controls.ModernPanel pnlFeedback;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Label lblExplanation;
        private PhishingGame.Controls.RoundedButton btnPause;
        private PhishingGame.Controls.RoundedButton btnHint;
        private PhishingGame.Controls.RoundedButton btnQuit;
        private PhishingGame.Controls.RoundedButton btnNext;
        private System.Windows.Forms.Timer timer;
    }
}
