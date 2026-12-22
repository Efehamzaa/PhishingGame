namespace PhishingGame.Forms
{
    partial class ProfileForm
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
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlInfo = new PhishingGame.Controls.ModernPanel();
            this.lblCreatedAtTitle = new System.Windows.Forms.Label();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.lblGameCountTitle = new System.Windows.Forms.Label();
            this.lblGameCount = new System.Windows.Forms.Label();
            this.lblBestScoreTitle = new System.Windows.Forms.Label();
            this.lblBestScore = new System.Windows.Forms.Label();
            this.lblUnlockedLevelTitle = new System.Windows.Forms.Label();
            this.lblUnlockedLevel = new System.Windows.Forms.Label();
            this.pnlBadges = new PhishingGame.Controls.ModernPanel();
            this.lblBadgesTitle = new System.Windows.Forms.Label();
            this.picBadge1 = new System.Windows.Forms.PictureBox();
            this.picBadge2 = new System.Windows.Forms.PictureBox();
            this.picBadge3 = new System.Windows.Forms.PictureBox();
            this.picBadge4 = new System.Windows.Forms.PictureBox();
            this.picBadge5 = new System.Windows.Forms.PictureBox();
            this.picBadge6 = new System.Windows.Forms.PictureBox();
            this.dgvBadges = new System.Windows.Forms.DataGridView();
            this.colBadge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new PhishingGame.Controls.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBadges)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblUsername);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(600, 90);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlHeader.SecondColor = System.Drawing.Color.FromArgb(147, 51, 234);
            //
            // lblUsername
            //
            this.lblUsername.Location = new System.Drawing.Point(0, 24);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(600, 42);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Kullanıcı";
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUsername.UseMnemonic = false;
            //
            // pnlInfo
            //
            this.pnlInfo.Controls.Add(this.lblCreatedAtTitle);
            this.pnlInfo.Controls.Add(this.lblCreatedAt);
            this.pnlInfo.Controls.Add(this.lblGameCountTitle);
            this.pnlInfo.Controls.Add(this.lblGameCount);
            this.pnlInfo.Controls.Add(this.lblBestScoreTitle);
            this.pnlInfo.Controls.Add(this.lblBestScore);
            this.pnlInfo.Controls.Add(this.lblUnlockedLevelTitle);
            this.pnlInfo.Controls.Add(this.lblUnlockedLevel);
            this.pnlInfo.Location = new System.Drawing.Point(24, 110);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(552, 96);
            this.pnlInfo.TabIndex = 2;
            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.Radius = 14;
            //
            // lblCreatedAtTitle
            //
            this.lblCreatedAtTitle.Location = new System.Drawing.Point(8, 18);
            this.lblCreatedAtTitle.Name = "lblCreatedAtTitle";
            this.lblCreatedAtTitle.Size = new System.Drawing.Size(134, 24);
            this.lblCreatedAtTitle.TabIndex = 3;
            this.lblCreatedAtTitle.Text = "Kayıt tarihi";
            this.lblCreatedAtTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCreatedAtTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCreatedAtTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblCreatedAt
            //
            this.lblCreatedAt.Location = new System.Drawing.Point(8, 44);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(134, 32);
            this.lblCreatedAt.TabIndex = 4;
            this.lblCreatedAt.Text = "-";
            this.lblCreatedAt.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCreatedAt.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCreatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblGameCountTitle
            //
            this.lblGameCountTitle.Location = new System.Drawing.Point(142, 18);
            this.lblGameCountTitle.Name = "lblGameCountTitle";
            this.lblGameCountTitle.Size = new System.Drawing.Size(134, 24);
            this.lblGameCountTitle.TabIndex = 5;
            this.lblGameCountTitle.Text = "Oyun sayısı";
            this.lblGameCountTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGameCountTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGameCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblGameCount
            //
            this.lblGameCount.Location = new System.Drawing.Point(142, 44);
            this.lblGameCount.Name = "lblGameCount";
            this.lblGameCount.Size = new System.Drawing.Size(134, 32);
            this.lblGameCount.TabIndex = 6;
            this.lblGameCount.Text = "-";
            this.lblGameCount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGameCount.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGameCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBestScoreTitle
            //
            this.lblBestScoreTitle.Location = new System.Drawing.Point(276, 18);
            this.lblBestScoreTitle.Name = "lblBestScoreTitle";
            this.lblBestScoreTitle.Size = new System.Drawing.Size(134, 24);
            this.lblBestScoreTitle.TabIndex = 7;
            this.lblBestScoreTitle.Text = "En yüksek skor";
            this.lblBestScoreTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBestScoreTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBestScoreTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBestScore
            //
            this.lblBestScore.Location = new System.Drawing.Point(276, 44);
            this.lblBestScore.Name = "lblBestScore";
            this.lblBestScore.Size = new System.Drawing.Size(134, 32);
            this.lblBestScore.TabIndex = 8;
            this.lblBestScore.Text = "-";
            this.lblBestScore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBestScore.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBestScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUnlockedLevelTitle
            //
            this.lblUnlockedLevelTitle.Location = new System.Drawing.Point(410, 18);
            this.lblUnlockedLevelTitle.Name = "lblUnlockedLevelTitle";
            this.lblUnlockedLevelTitle.Size = new System.Drawing.Size(134, 24);
            this.lblUnlockedLevelTitle.TabIndex = 9;
            this.lblUnlockedLevelTitle.Text = "Açılan seviye";
            this.lblUnlockedLevelTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUnlockedLevelTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUnlockedLevelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUnlockedLevel
            //
            this.lblUnlockedLevel.Location = new System.Drawing.Point(410, 44);
            this.lblUnlockedLevel.Name = "lblUnlockedLevel";
            this.lblUnlockedLevel.Size = new System.Drawing.Size(134, 32);
            this.lblUnlockedLevel.TabIndex = 10;
            this.lblUnlockedLevel.Text = "-";
            this.lblUnlockedLevel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblUnlockedLevel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUnlockedLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlBadges
            //
            this.pnlBadges.Controls.Add(this.lblBadgesTitle);
            this.pnlBadges.Controls.Add(this.picBadge1);
            this.pnlBadges.Controls.Add(this.picBadge2);
            this.pnlBadges.Controls.Add(this.picBadge3);
            this.pnlBadges.Controls.Add(this.picBadge4);
            this.pnlBadges.Controls.Add(this.picBadge5);
            this.pnlBadges.Controls.Add(this.picBadge6);
            this.pnlBadges.Controls.Add(this.dgvBadges);
            this.pnlBadges.Location = new System.Drawing.Point(24, 222);
            this.pnlBadges.Name = "pnlBadges";
            this.pnlBadges.Size = new System.Drawing.Size(552, 354);
            this.pnlBadges.TabIndex = 11;
            this.pnlBadges.BackColor = System.Drawing.Color.White;
            this.pnlBadges.Radius = 14;
            //
            // lblBadgesTitle
            //
            this.lblBadgesTitle.Location = new System.Drawing.Point(18, 14);
            this.lblBadgesTitle.Name = "lblBadgesTitle";
            this.lblBadgesTitle.Size = new System.Drawing.Size(500, 26);
            this.lblBadgesTitle.TabIndex = 12;
            this.lblBadgesTitle.Text = "Rozetler";
            this.lblBadgesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBadgesTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            //
            // picBadge1
            //
            this.picBadge1.Location = new System.Drawing.Point(35, 46);
            this.picBadge1.Name = "picBadge1";
            this.picBadge1.Size = new System.Drawing.Size(52, 52);
            this.picBadge1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge1.TabStop = false;
            //
            // picBadge2
            //
            this.picBadge2.Location = new System.Drawing.Point(121, 46);
            this.picBadge2.Name = "picBadge2";
            this.picBadge2.Size = new System.Drawing.Size(52, 52);
            this.picBadge2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge2.TabStop = false;
            //
            // picBadge3
            //
            this.picBadge3.Location = new System.Drawing.Point(207, 46);
            this.picBadge3.Name = "picBadge3";
            this.picBadge3.Size = new System.Drawing.Size(52, 52);
            this.picBadge3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge3.TabStop = false;
            //
            // picBadge4
            //
            this.picBadge4.Location = new System.Drawing.Point(293, 46);
            this.picBadge4.Name = "picBadge4";
            this.picBadge4.Size = new System.Drawing.Size(52, 52);
            this.picBadge4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge4.TabStop = false;
            //
            // picBadge5
            //
            this.picBadge5.Location = new System.Drawing.Point(379, 46);
            this.picBadge5.Name = "picBadge5";
            this.picBadge5.Size = new System.Drawing.Size(52, 52);
            this.picBadge5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge5.TabStop = false;
            //
            // picBadge6
            //
            this.picBadge6.Location = new System.Drawing.Point(465, 46);
            this.picBadge6.Name = "picBadge6";
            this.picBadge6.Size = new System.Drawing.Size(52, 52);
            this.picBadge6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge6.TabStop = false;
            //
            // dgvBadges
            //
            this.dgvBadges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBadges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colBadge, this.colHow, this.colDate });
            this.dgvBadges.Location = new System.Drawing.Point(18, 110);
            this.dgvBadges.Name = "dgvBadges";
            this.dgvBadges.Size = new System.Drawing.Size(516, 230);
            this.dgvBadges.TabIndex = 13;
            this.dgvBadges.AllowUserToAddRows = false;
            this.dgvBadges.AllowUserToDeleteRows = false;
            this.dgvBadges.AllowUserToResizeRows = false;
            this.dgvBadges.BackgroundColor = System.Drawing.Color.White;
            this.dgvBadges.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBadges.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBadges.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBadges.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvBadges.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.dgvBadges.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvBadges.EnableHeadersVisualStyles = false;
            this.dgvBadges.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvBadges.ReadOnly = true;
            this.dgvBadges.RowHeadersVisible = false;
            this.dgvBadges.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            this.dgvBadges.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvBadges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBadges.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvBadges.RowTemplate.Height = 32;
            this.dgvBadges.ScrollBars = System.Windows.Forms.ScrollBars.None;
            //
            // colBadge
            //
            this.colBadge.Name = "colBadge";
            this.colBadge.HeaderText = "Rozet";
            this.colBadge.Width = 130;
            this.colBadge.ReadOnly = true;
            //
            // colHow
            //
            this.colHow.Name = "colHow";
            this.colHow.HeaderText = "Nasıl kazanılır";
            this.colHow.Width = 280;
            this.colHow.ReadOnly = true;
            //
            // colDate
            //
            this.colDate.Name = "colDate";
            this.colDate.HeaderText = "Durum";
            this.colDate.Width = 100;
            this.colDate.ReadOnly = true;
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(200, 592);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(200, 44);
            this.btnClose.TabIndex = 14;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // ProfileForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(600, 654);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlBadges);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProfileForm";
            this.Text = "Profil";
            this.AcceptButton = this.btnClose;
            this.CancelButton = this.btnClose;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.picBadge1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBadges)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PhishingGame.Controls.ModernPanel pnlHeader;
        private System.Windows.Forms.Label lblUsername;
        private PhishingGame.Controls.ModernPanel pnlInfo;
        private System.Windows.Forms.Label lblCreatedAtTitle;
        private System.Windows.Forms.Label lblCreatedAt;
        private System.Windows.Forms.Label lblGameCountTitle;
        private System.Windows.Forms.Label lblGameCount;
        private System.Windows.Forms.Label lblBestScoreTitle;
        private System.Windows.Forms.Label lblBestScore;
        private System.Windows.Forms.Label lblUnlockedLevelTitle;
        private System.Windows.Forms.Label lblUnlockedLevel;
        private PhishingGame.Controls.ModernPanel pnlBadges;
        private System.Windows.Forms.Label lblBadgesTitle;
        private System.Windows.Forms.PictureBox picBadge1;
        private System.Windows.Forms.PictureBox picBadge2;
        private System.Windows.Forms.PictureBox picBadge3;
        private System.Windows.Forms.PictureBox picBadge4;
        private System.Windows.Forms.PictureBox picBadge5;
        private System.Windows.Forms.PictureBox picBadge6;
        private System.Windows.Forms.DataGridView dgvBadges;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBadge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private PhishingGame.Controls.RoundedButton btnClose;
    }
}
