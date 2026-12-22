namespace PhishingGame.Forms
{
    partial class ResultForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartResultArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend chartResultLegend = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series chartResultSeries = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlHeader = new PhishingGame.Controls.ModernPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblCounts = new System.Windows.Forms.Label();
            this.lblBadges = new System.Windows.Forms.Label();
            this.chartResult = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlWrong = new PhishingGame.Controls.ModernPanel();
            this.lblWrongTitle = new System.Windows.Forms.Label();
            this.dgvWrong = new System.Windows.Forms.DataGridView();
            this.colContent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnswer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExplanation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnReplay = new PhishingGame.Controls.RoundedButton();
            this.btnMenu = new PhishingGame.Controls.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWrong)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblMessage);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 100);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(0, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Sonuç";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMessage
            //
            this.lblMessage.Location = new System.Drawing.Point(0, 60);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(800, 24);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.Text = "Mesaj";
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblScore
            //
            this.lblScore.Location = new System.Drawing.Point(24, 112);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(440, 44);
            this.lblScore.TabIndex = 3;
            this.lblScore.Text = "Puan: 0";
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblCounts
            //
            this.lblCounts.Location = new System.Drawing.Point(24, 158);
            this.lblCounts.Name = "lblCounts";
            this.lblCounts.Size = new System.Drawing.Size(440, 26);
            this.lblCounts.TabIndex = 4;
            this.lblCounts.Text = "Doğru: 0     Yanlış: 0";
            this.lblCounts.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCounts.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCounts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBadges
            //
            this.lblBadges.Location = new System.Drawing.Point(24, 188);
            this.lblBadges.Name = "lblBadges";
            this.lblBadges.Size = new System.Drawing.Size(440, 46);
            this.lblBadges.TabIndex = 5;
            this.lblBadges.Text = "";
            this.lblBadges.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBadges.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblBadges.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // chartResult
            //
            chartResultArea.BackColor = System.Drawing.Color.Transparent;
            chartResultArea.Name = "Alan";
            this.chartResult.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.chartResult.ChartAreas.Add(chartResultArea);
            chartResultLegend.BackColor = System.Drawing.Color.Transparent;
            chartResultLegend.Font = new System.Drawing.Font("Segoe UI", 10F);
            chartResultLegend.IsTextAutoFit = false;
            chartResultLegend.Name = "Aciklama";
            this.chartResult.Legends.Add(chartResultLegend);
            chartResultSeries.ChartArea = "Alan";
            chartResultSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            chartResultSeries.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartResultSeries.IsValueShownAsLabel = true;
            chartResultSeries.LabelForeColor = System.Drawing.Color.White;
            chartResultSeries.Legend = "Aciklama";
            chartResultSeries.Name = "Cevaplar";
            this.chartResult.Series.Add(chartResultSeries);
            this.chartResult.Location = new System.Drawing.Point(476, 106);
            this.chartResult.Name = "chartResult";
            this.chartResult.Size = new System.Drawing.Size(300, 146);
            this.chartResult.TabIndex = 11;
            //
            // pnlWrong
            //
            this.pnlWrong.Controls.Add(this.lblWrongTitle);
            this.pnlWrong.Controls.Add(this.dgvWrong);
            this.pnlWrong.Location = new System.Drawing.Point(24, 260);
            this.pnlWrong.Name = "pnlWrong";
            this.pnlWrong.Size = new System.Drawing.Size(752, 270);
            this.pnlWrong.TabIndex = 6;
            this.pnlWrong.BackColor = System.Drawing.Color.White;
            this.pnlWrong.Radius = 14;
            //
            // lblWrongTitle
            //
            this.lblWrongTitle.Location = new System.Drawing.Point(18, 14);
            this.lblWrongTitle.Name = "lblWrongTitle";
            this.lblWrongTitle.Size = new System.Drawing.Size(700, 24);
            this.lblWrongTitle.TabIndex = 7;
            this.lblWrongTitle.Text = "Yanlış cevapladığın mesajlar";
            this.lblWrongTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblWrongTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            //
            // dgvWrong
            //
            this.dgvWrong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWrong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colContent, this.colAnswer, this.colExplanation });
            this.dgvWrong.Location = new System.Drawing.Point(18, 46);
            this.dgvWrong.Name = "dgvWrong";
            this.dgvWrong.Size = new System.Drawing.Size(716, 208);
            this.dgvWrong.TabIndex = 8;
            this.dgvWrong.AllowUserToAddRows = false;
            this.dgvWrong.AllowUserToDeleteRows = false;
            this.dgvWrong.AllowUserToResizeRows = false;
            this.dgvWrong.BackgroundColor = System.Drawing.Color.White;
            this.dgvWrong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWrong.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvWrong.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvWrong.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvWrong.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.dgvWrong.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvWrong.EnableHeadersVisualStyles = false;
            this.dgvWrong.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvWrong.ReadOnly = true;
            this.dgvWrong.RowHeadersVisible = false;
            this.dgvWrong.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            this.dgvWrong.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvWrong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWrong.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvWrong.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.dgvWrong.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            //
            // colContent
            //
            this.colContent.Name = "colContent";
            this.colContent.HeaderText = "Mesaj";
            this.colContent.Width = 300;
            this.colContent.ReadOnly = true;
            //
            // colAnswer
            //
            this.colAnswer.Name = "colAnswer";
            this.colAnswer.HeaderText = "Doğru cevap";
            this.colAnswer.Width = 95;
            this.colAnswer.ReadOnly = true;
            //
            // colExplanation
            //
            this.colExplanation.Name = "colExplanation";
            this.colExplanation.HeaderText = "Açıklama";
            this.colExplanation.Width = 300;
            this.colExplanation.ReadOnly = true;
            //
            // btnReplay
            //
            this.btnReplay.Location = new System.Drawing.Point(396, 546);
            this.btnReplay.Name = "btnReplay";
            this.btnReplay.Size = new System.Drawing.Size(185, 46);
            this.btnReplay.TabIndex = 9;
            this.btnReplay.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnReplay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReplay.ForeColor = System.Drawing.Color.White;
            this.btnReplay.Text = "Tekrar Oyna";
            this.btnReplay.UseVisualStyleBackColor = false;
            this.btnReplay.DialogResult = System.Windows.Forms.DialogResult.Retry;
            //
            // btnMenu
            //
            this.btnMenu.Location = new System.Drawing.Point(591, 546);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(185, 46);
            this.btnMenu.TabIndex = 10;
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Text = "Ana Menü";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.DialogResult = System.Windows.Forms.DialogResult.OK;
            //
            // ResultForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(800, 610);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblCounts);
            this.Controls.Add(this.lblBadges);
            this.Controls.Add(this.chartResult);
            this.Controls.Add(this.pnlWrong);
            this.Controls.Add(this.btnReplay);
            this.Controls.Add(this.btnMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ResultForm";
            this.Text = "Phishing Avcısı - Sonuç";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Shown += new System.EventHandler(this.ResultForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.chartResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWrong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PhishingGame.Controls.ModernPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblCounts;
        private System.Windows.Forms.Label lblBadges;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult;
        private PhishingGame.Controls.ModernPanel pnlWrong;
        private System.Windows.Forms.Label lblWrongTitle;
        private System.Windows.Forms.DataGridView dgvWrong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnswer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExplanation;
        private PhishingGame.Controls.RoundedButton btnReplay;
        private PhishingGame.Controls.RoundedButton btnMenu;
    }
}
