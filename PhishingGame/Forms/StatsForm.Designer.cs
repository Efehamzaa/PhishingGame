namespace PhishingGame.Forms
{
    partial class StatsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartPieChartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series chartPieSeries = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title chartPieTitle = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartColumnChartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series chartColumnSeries = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title chartColumnTitle = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartLineChartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series chartLineSeries = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title chartLineTitle = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartLeadersChartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series chartLeadersSeries = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title chartLeadersTitle = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCharts = new System.Windows.Forms.TabPage();
            this.tabLeaderboard = new System.Windows.Forms.TabPage();
            this.lblNoData = new System.Windows.Forms.Label();
            this.chartPie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartColumn = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartLine = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartLeaders = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cmbLevel = new System.Windows.Forms.ComboBox();
            this.lblLeaderboardInfo = new System.Windows.Forms.Label();
            this.dgvLeaderboard = new System.Windows.Forms.DataGridView();
            this.colRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlayer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGames = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblWeakTitle = new System.Windows.Forms.Label();
            this.lblWeakHint = new System.Windows.Forms.Label();
            this.btnExport = new PhishingGame.Controls.RoundedButton();
            this.btnClose = new PhishingGame.Controls.RoundedButton();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartColumn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLeaders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaderboard)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabCharts.SuspendLayout();
            this.tabLeaderboard.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabCharts);
            this.tabControl.Controls.Add(this.tabLeaderboard);
            this.tabControl.Location = new System.Drawing.Point(15, 15);
            this.tabControl.Name = "tabControl";
            this.tabControl.Size = new System.Drawing.Size(850, 500);
            this.tabControl.TabIndex = 0;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.SelectedIndex = 0;
            //
            // tabCharts
            //
            this.tabCharts.Controls.Add(this.lblNoData);
            this.tabCharts.Controls.Add(this.chartPie);
            this.tabCharts.Controls.Add(this.chartColumn);
            this.tabCharts.Controls.Add(this.chartLine);
            this.tabCharts.Location = new System.Drawing.Point(4, 26);
            this.tabCharts.Name = "tabCharts";
            this.tabCharts.Size = new System.Drawing.Size(842, 470);
            this.tabCharts.TabIndex = 1;
            this.tabCharts.Text = "Grafiklerim";
            this.tabCharts.BackColor = System.Drawing.Color.White;
            //
            // tabLeaderboard
            //
            this.tabLeaderboard.Controls.Add(this.lblLevel);
            this.tabLeaderboard.Controls.Add(this.cmbLevel);
            this.tabLeaderboard.Controls.Add(this.lblLeaderboardInfo);
            this.tabLeaderboard.Controls.Add(this.dgvLeaderboard);
            this.tabLeaderboard.Controls.Add(this.chartLeaders);
            this.tabLeaderboard.Location = new System.Drawing.Point(4, 26);
            this.tabLeaderboard.Name = "tabLeaderboard";
            this.tabLeaderboard.Size = new System.Drawing.Size(842, 470);
            this.tabLeaderboard.TabIndex = 2;
            this.tabLeaderboard.Text = "Liderlik";
            this.tabLeaderboard.BackColor = System.Drawing.Color.White;
            //
            // lblNoData
            //
            this.lblNoData.Location = new System.Drawing.Point(10, 200);
            this.lblNoData.Name = "lblNoData";
            this.lblNoData.Size = new System.Drawing.Size(820, 40);
            this.lblNoData.TabIndex = 3;
            this.lblNoData.Text = "Henüz tamamlanmış oyunun yok. Bir seviye oynayınca grafiklerin burada görünecek.";
            this.lblNoData.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblNoData.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // chartPie
            //
            chartPieChartArea.Name = "Alan";
            chartPieSeries.Label = "#VALX: #VAL";
            chartPieSeries.LabelForeColor = System.Drawing.Color.White;
            this.chartPie.ChartAreas.Add(chartPieChartArea);
            chartPieSeries.ChartArea = "Alan";
            chartPieSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            chartPieSeries.IsValueShownAsLabel = true;
            chartPieSeries.Name = "Cevaplar";
            this.chartPie.Series.Add(chartPieSeries);
            chartPieTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartPieTitle.Name = "Baslik";
            chartPieTitle.Text = "Doğru / Yanlış";
            this.chartPie.Titles.Add(chartPieTitle);
            this.chartPie.Location = new System.Drawing.Point(10, 10);
            this.chartPie.Name = "chartPie";
            this.chartPie.Size = new System.Drawing.Size(405, 225);
            this.chartPie.TabIndex = 4;
            //
            // chartColumn
            //
            chartColumnChartArea.Name = "Alan";
            chartColumnChartArea.AxisX.Interval = 1D;
            chartColumnChartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartColumnChartArea.AxisX.MajorGrid.Enabled = false;
            chartColumnChartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartColumnChartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(226, 232, 240);
            chartColumnChartArea.AxisY.Minimum = 0D;
            chartColumnChartArea.AxisY.LabelStyle.Enabled = false;
            chartColumnSeries.Color = System.Drawing.Color.FromArgb(220, 38, 38);
            this.chartColumn.ChartAreas.Add(chartColumnChartArea);
            chartColumnSeries.ChartArea = "Alan";
            chartColumnSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartColumnSeries.IsValueShownAsLabel = true;
            chartColumnSeries.Name = "Hata";
            this.chartColumn.Series.Add(chartColumnSeries);
            chartColumnTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartColumnTitle.Name = "Baslik";
            chartColumnTitle.Text = "Kategoriye göre hata sayısı";
            this.chartColumn.Titles.Add(chartColumnTitle);
            this.chartColumn.Location = new System.Drawing.Point(425, 10);
            this.chartColumn.Name = "chartColumn";
            this.chartColumn.Size = new System.Drawing.Size(405, 225);
            this.chartColumn.TabIndex = 5;
            //
            // chartLine
            //
            chartLineChartArea.Name = "Alan";
            chartLineChartArea.AxisX.Interval = 1D;
            chartLineChartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartLineChartArea.AxisX.MajorGrid.Enabled = false;
            chartLineChartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartLineChartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(226, 232, 240);
            chartLineChartArea.AxisY.Minimum = 0D;
            chartLineSeries.BorderWidth = 3;
            chartLineSeries.Color = System.Drawing.Color.FromArgb(79, 70, 229);
            chartLineSeries.MarkerSize = 9;
            chartLineSeries.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            this.chartLine.ChartAreas.Add(chartLineChartArea);
            chartLineSeries.ChartArea = "Alan";
            chartLineSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            chartLineSeries.IsValueShownAsLabel = true;
            chartLineSeries.Name = "Puan";
            this.chartLine.Series.Add(chartLineSeries);
            chartLineTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartLineTitle.Name = "Baslik";
            chartLineTitle.Text = "Son 10 oyunun puanı (eskiden yeniye)";
            this.chartLine.Titles.Add(chartLineTitle);
            this.chartLine.Location = new System.Drawing.Point(10, 242);
            this.chartLine.Name = "chartLine";
            this.chartLine.Size = new System.Drawing.Size(820, 225);
            this.chartLine.TabIndex = 6;
            //
            // lblLevel
            //
            this.lblLevel.Location = new System.Drawing.Point(20, 18);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(60, 26);
            this.lblLevel.TabIndex = 7;
            this.lblLevel.Text = "Seviye:";
            this.lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbLevel
            //
            this.cmbLevel.Items.AddRange(new object[] { "Seviye 1", "Seviye 2", "Seviye 3" });
            this.cmbLevel.Location = new System.Drawing.Point(85, 18);
            this.cmbLevel.Name = "cmbLevel";
            this.cmbLevel.Size = new System.Drawing.Size(130, 25);
            this.cmbLevel.TabIndex = 8;
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.SelectedIndexChanged += new System.EventHandler(this.cmbLevel_SelectedIndexChanged);
            //
            // lblLeaderboardInfo
            //
            this.lblLeaderboardInfo.Location = new System.Drawing.Point(235, 18);
            this.lblLeaderboardInfo.Name = "lblLeaderboardInfo";
            this.lblLeaderboardInfo.Size = new System.Drawing.Size(500, 26);
            this.lblLeaderboardInfo.TabIndex = 9;
            this.lblLeaderboardInfo.Text = "Her oyuncunun en iyi skoru, ilk 10 kişi";
            this.lblLeaderboardInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLeaderboardInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvLeaderboard
            //
            this.dgvLeaderboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeaderboard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colRank, this.colPlayer, this.colBest, this.colGames });
            this.dgvLeaderboard.Location = new System.Drawing.Point(20, 58);
            this.dgvLeaderboard.Name = "dgvLeaderboard";
            this.dgvLeaderboard.Size = new System.Drawing.Size(420, 390);
            this.dgvLeaderboard.TabIndex = 10;
            this.dgvLeaderboard.AllowUserToAddRows = false;
            this.dgvLeaderboard.AllowUserToDeleteRows = false;
            this.dgvLeaderboard.AllowUserToResizeRows = false;
            this.dgvLeaderboard.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeaderboard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLeaderboard.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLeaderboard.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.dgvLeaderboard.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvLeaderboard.EnableHeadersVisualStyles = false;
            this.dgvLeaderboard.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvLeaderboard.ReadOnly = true;
            this.dgvLeaderboard.RowHeadersVisible = false;
            this.dgvLeaderboard.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            this.dgvLeaderboard.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvLeaderboard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLeaderboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvLeaderboard.RowTemplate.Height = 32;
            //
            // chartLeaders
            //
            chartLeadersChartArea.Name = "Alan";
            chartLeadersChartArea.AxisX.Interval = 1D;
            chartLeadersChartArea.AxisX.IsReversed = true;
            chartLeadersChartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartLeadersChartArea.AxisX.MajorGrid.Enabled = false;
            chartLeadersChartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(203, 213, 225);
            chartLeadersChartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(226, 232, 240);
            chartLeadersChartArea.AxisY.Minimum = 0D;
            chartLeadersChartArea.AxisY.LabelStyle.Enabled = false;
            chartLeadersSeries.Color = System.Drawing.Color.FromArgb(165, 180, 252);
            this.chartLeaders.ChartAreas.Add(chartLeadersChartArea);
            chartLeadersSeries.ChartArea = "Alan";
            chartLeadersSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            chartLeadersSeries.IsValueShownAsLabel = true;
            chartLeadersSeries.Name = "Puan";
            this.chartLeaders.Series.Add(chartLeadersSeries);
            chartLeadersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartLeadersTitle.Name = "Baslik";
            chartLeadersTitle.Text = "En iyi skorlar";
            this.chartLeaders.Titles.Add(chartLeadersTitle);
            this.chartLeaders.Location = new System.Drawing.Point(450, 58);
            this.chartLeaders.Name = "chartLeaders";
            this.chartLeaders.Size = new System.Drawing.Size(380, 390);
            this.chartLeaders.TabIndex = 15;
            //
            // colRank
            //
            this.colRank.Name = "colRank";
            this.colRank.HeaderText = "Sıra";
            this.colRank.Width = 50;
            this.colRank.ReadOnly = true;
            //
            // colPlayer
            //
            this.colPlayer.Name = "colPlayer";
            this.colPlayer.HeaderText = "Oyuncu";
            this.colPlayer.Width = 170;
            this.colPlayer.ReadOnly = true;
            //
            // colBest
            //
            this.colBest.Name = "colBest";
            this.colBest.HeaderText = "En iyi skor";
            this.colBest.Width = 95;
            this.colBest.ReadOnly = true;
            //
            // colGames
            //
            this.colGames.Name = "colGames";
            this.colGames.HeaderText = "Oyun sayısı";
            this.colGames.Width = 100;
            this.colGames.ReadOnly = true;
            //
            // lblWeakTitle
            //
            this.lblWeakTitle.Location = new System.Drawing.Point(16, 522);
            this.lblWeakTitle.Name = "lblWeakTitle";
            this.lblWeakTitle.Size = new System.Drawing.Size(480, 22);
            this.lblWeakTitle.TabIndex = 11;
            this.lblWeakTitle.Text = "";
            this.lblWeakTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWeakTitle.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            //
            // lblWeakHint
            //
            this.lblWeakHint.Location = new System.Drawing.Point(16, 544);
            this.lblWeakHint.Name = "lblWeakHint";
            this.lblWeakHint.Size = new System.Drawing.Size(480, 36);
            this.lblWeakHint.TabIndex = 12;
            this.lblWeakHint.Text = "";
            this.lblWeakHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            //
            // btnExport
            //
            this.btnExport.Location = new System.Drawing.Point(505, 530);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(190, 42);
            this.btnExport.TabIndex = 13;
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Text = "Raporu Dışa Aktar";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(705, 530);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 42);
            this.btnClose.TabIndex = 14;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // saveFileDialog
            //
            this.saveFileDialog.DefaultExt = "csv";
            this.saveFileDialog.FileName = "rapor.csv";
            this.saveFileDialog.Filter = "CSV dosyası (*.csv)|*.csv";
            this.saveFileDialog.Title = "Raporu Kaydet";
            //
            // StatsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(880, 590);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblWeakTitle);
            this.Controls.Add(this.lblWeakHint);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StatsForm";
            this.Text = "İstatistikler";
            this.CancelButton = this.btnClose;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartColumn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLeaders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaderboard)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabControl.PerformLayout();
            this.tabCharts.ResumeLayout(false);
            this.tabCharts.PerformLayout();
            this.tabLeaderboard.ResumeLayout(false);
            this.tabLeaderboard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabCharts;
        private System.Windows.Forms.TabPage tabLeaderboard;
        private System.Windows.Forms.Label lblNoData;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPie;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartColumn;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLine;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLeaders;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.Label lblLeaderboardInfo;
        private System.Windows.Forms.DataGridView dgvLeaderboard;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlayer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGames;
        private System.Windows.Forms.Label lblWeakTitle;
        private System.Windows.Forms.Label lblWeakHint;
        private PhishingGame.Controls.RoundedButton btnExport;
        private PhishingGame.Controls.RoundedButton btnClose;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
