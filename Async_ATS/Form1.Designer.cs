namespace Async_ATS
{
    partial class AsyncForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnlAverageInfo = new System.Windows.Forms.Panel();
            this.lblAverageCurrent = new System.Windows.Forms.Label();
            this.lblAverageProgress = new System.Windows.Forms.Label();
            this.pnlAverageResult = new System.Windows.Forms.Panel();
            this.lblAverageResultLabel = new System.Windows.Forms.Label();
            this.lblAverageResult = new System.Windows.Forms.Label();
            this.btnCancelAverage = new System.Windows.Forms.Button();
            this.btnCalculateAverage = new System.Windows.Forms.Button();
            this.dgvVector = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnlClockDisplay = new System.Windows.Forms.Panel();
            this.lblClockDate = new System.Windows.Forms.Label();
            this.lblClockTime = new System.Windows.Forms.Label();
            this.pnlClockIndicator = new System.Windows.Forms.Panel();
            this.lblClockStatus = new System.Windows.Forms.Label();
            this.btnClock = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.pnlStatsResults = new System.Windows.Forms.Panel();
            this.lblStatsRate = new System.Windows.Forms.Label();
            this.lblStatsRejected = new System.Windows.Forms.Label();
            this.lblStatsAccepted = new System.Windows.Forms.Label();
            this.lblStatsTotal = new System.Windows.Forms.Label();
            this.lblStatsResult = new System.Windows.Forms.Label();
            this.pnlAnalysisProgress = new System.Windows.Forms.Panel();
            this.progressBarAnalysis = new System.Windows.Forms.ProgressBar();
            this.lblRejectedCount = new System.Windows.Forms.Label();
            this.lblAcceptedCount = new System.Windows.Forms.Label();
            this.lblAnalysisProgress = new System.Windows.Forms.Label();
            this.btnCancelAnalysis = new System.Windows.Forms.Button();
            this.btnAnalyzeStats = new System.Windows.Forms.Button();
            this.dgvCallHistory = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.pnlAverageInfo.SuspendLayout();
            this.pnlAverageResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVector)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.pnlClockDisplay.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.pnlStatsResults.SuspendLayout();
            this.pnlAnalysisProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCallHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.tabPage2);
            this.tabControl.Controls.Add(this.tabPage3);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(810, 532);
            this.tabControl.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.pnlAverageInfo);
            this.tabPage1.Controls.Add(this.pnlAverageResult);
            this.tabPage1.Controls.Add(this.btnCancelAverage);
            this.tabPage1.Controls.Add(this.btnCalculateAverage);
            this.tabPage1.Controls.Add(this.dgvVector);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(802, 499);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "📊 Расчет среднего";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // pnlAverageInfo
            // 
            this.pnlAverageInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAverageInfo.Controls.Add(this.lblAverageCurrent);
            this.pnlAverageInfo.Controls.Add(this.lblAverageProgress);
            this.pnlAverageInfo.Location = new System.Drawing.Point(6, 50);
            this.pnlAverageInfo.Name = "pnlAverageInfo";
            this.pnlAverageInfo.Size = new System.Drawing.Size(300, 55);
            this.pnlAverageInfo.TabIndex = 4;
            // 
            // lblAverageCurrent
            // 
            this.lblAverageCurrent.AutoSize = true;
            this.lblAverageCurrent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAverageCurrent.Location = new System.Drawing.Point(10, 30);
            this.lblAverageCurrent.Name = "lblAverageCurrent";
            this.lblAverageCurrent.Size = new System.Drawing.Size(156, 20);
            this.lblAverageCurrent.TabIndex = 1;
            this.lblAverageCurrent.Text = "Текущее среднее: —";
            // 
            // lblAverageProgress
            // 
            this.lblAverageProgress.AutoSize = true;
            this.lblAverageProgress.Location = new System.Drawing.Point(10, 8);
            this.lblAverageProgress.Name = "lblAverageProgress";
            this.lblAverageProgress.Size = new System.Drawing.Size(118, 20);
            this.lblAverageProgress.TabIndex = 0;
            this.lblAverageProgress.Text = "Обработано: —";
            // 
            // pnlAverageResult
            // 
            this.pnlAverageResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(240)))));
            this.pnlAverageResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAverageResult.Controls.Add(this.lblAverageResultLabel);
            this.pnlAverageResult.Controls.Add(this.lblAverageResult);
            this.pnlAverageResult.Location = new System.Drawing.Point(312, 50);
            this.pnlAverageResult.Name = "pnlAverageResult";
            this.pnlAverageResult.Size = new System.Drawing.Size(480, 55);
            this.pnlAverageResult.TabIndex = 3;
            // 
            // lblAverageResultLabel
            // 
            this.lblAverageResultLabel.AutoSize = true;
            this.lblAverageResultLabel.Location = new System.Drawing.Point(10, 8);
            this.lblAverageResultLabel.Name = "lblAverageResultLabel";
            this.lblAverageResultLabel.Size = new System.Drawing.Size(152, 20);
            this.lblAverageResultLabel.TabIndex = 1;
            this.lblAverageResultLabel.Text = "Итоговый результат:";
            // 
            // lblAverageResult
            // 
            this.lblAverageResult.AutoSize = true;
            this.lblAverageResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAverageResult.Location = new System.Drawing.Point(10, 28);
            this.lblAverageResult.Name = "lblAverageResult";
            this.lblAverageResult.Size = new System.Drawing.Size(32, 28);
            this.lblAverageResult.TabIndex = 0;
            this.lblAverageResult.Text = "—";
            // 
            // btnCancelAverage
            // 
            this.btnCancelAverage.BackColor = System.Drawing.Color.OrangeRed;
            this.btnCancelAverage.Enabled = false;
            this.btnCancelAverage.ForeColor = System.Drawing.Color.White;
            this.btnCancelAverage.Location = new System.Drawing.Point(220, 10);
            this.btnCancelAverage.Name = "btnCancelAverage";
            this.btnCancelAverage.Size = new System.Drawing.Size(100, 32);
            this.btnCancelAverage.TabIndex = 2;
            this.btnCancelAverage.Text = "Отмена";
            this.btnCancelAverage.UseVisualStyleBackColor = false;
            this.btnCancelAverage.Click += new System.EventHandler(this.btnCancelAverage_Click);
            // 
            // btnCalculateAverage
            // 
            this.btnCalculateAverage.Location = new System.Drawing.Point(10, 10);
            this.btnCalculateAverage.Name = "btnCalculateAverage";
            this.btnCalculateAverage.Size = new System.Drawing.Size(200, 32);
            this.btnCalculateAverage.TabIndex = 1;
            this.btnCalculateAverage.Text = "Запустить расчет";
            this.btnCalculateAverage.Click += new System.EventHandler(this.btnCalculateAverage_Click);
            // 
            // dgvVector
            // 
            this.dgvVector.AllowUserToAddRows = false;
            this.dgvVector.AllowUserToDeleteRows = false;
            this.dgvVector.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVector.Location = new System.Drawing.Point(6, 115);
            this.dgvVector.Name = "dgvVector";
            this.dgvVector.ReadOnly = true;
            this.dgvVector.RowHeadersWidth = 51;
            this.dgvVector.RowTemplate.Height = 24;
            this.dgvVector.Size = new System.Drawing.Size(790, 330);
            this.dgvVector.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.pnlClockDisplay);
            this.tabPage2.Controls.Add(this.btnClock);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(802, 457);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "🕐 Системные часы";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // pnlClockDisplay
            // 
            this.pnlClockDisplay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlClockDisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClockDisplay.Controls.Add(this.lblClockDate);
            this.pnlClockDisplay.Controls.Add(this.lblClockTime);
            this.pnlClockDisplay.Controls.Add(this.pnlClockIndicator);
            this.pnlClockDisplay.Controls.Add(this.lblClockStatus);
            this.pnlClockDisplay.Location = new System.Drawing.Point(10, 60);
            this.pnlClockDisplay.Name = "pnlClockDisplay";
            this.pnlClockDisplay.Size = new System.Drawing.Size(780, 380);
            this.pnlClockDisplay.TabIndex = 1;
            // 
            // lblClockDate
            // 
            this.lblClockDate.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblClockDate.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblClockDate.Location = new System.Drawing.Point(201, 235);
            this.lblClockDate.Name = "lblClockDate";
            this.lblClockDate.Size = new System.Drawing.Size(380, 50);
            this.lblClockDate.TabIndex = 3;
            this.lblClockDate.Text = "01.01.2026";
            this.lblClockDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblClockTime
            // 
            this.lblClockTime.Font = new System.Drawing.Font("Consolas", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblClockTime.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblClockTime.Location = new System.Drawing.Point(150, 120);
            this.lblClockTime.Name = "lblClockTime";
            this.lblClockTime.Size = new System.Drawing.Size(480, 100);
            this.lblClockTime.TabIndex = 2;
            this.lblClockTime.Text = "00:00:00";
            this.lblClockTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlClockIndicator
            // 
            this.pnlClockIndicator.BackColor = System.Drawing.Color.Gray;
            this.pnlClockIndicator.Location = new System.Drawing.Point(473, 60);
            this.pnlClockIndicator.Name = "pnlClockIndicator";
            this.pnlClockIndicator.Size = new System.Drawing.Size(20, 20);
            this.pnlClockIndicator.TabIndex = 1;
            // 
            // lblClockStatus
            // 
            this.lblClockStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblClockStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblClockStatus.Location = new System.Drawing.Point(280, 55);
            this.lblClockStatus.Name = "lblClockStatus";
            this.lblClockStatus.Size = new System.Drawing.Size(220, 30);
            this.lblClockStatus.TabIndex = 0;
            this.lblClockStatus.Text = "СИСТЕМНЫЕ ЧАСЫ";
            this.lblClockStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClock
            // 
            this.btnClock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClock.Location = new System.Drawing.Point(10, 10);
            this.btnClock.Name = "btnClock";
            this.btnClock.Size = new System.Drawing.Size(200, 40);
            this.btnClock.TabIndex = 0;
            this.btnClock.Text = "Запустить часы";
            this.btnClock.Click += new System.EventHandler(this.btnClock_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.pnlStatsResults);
            this.tabPage3.Controls.Add(this.pnlAnalysisProgress);
            this.tabPage3.Controls.Add(this.btnCancelAnalysis);
            this.tabPage3.Controls.Add(this.btnAnalyzeStats);
            this.tabPage3.Controls.Add(this.dgvCallHistory);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(802, 457);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "📞 Статистика звонков";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // pnlStatsResults
            // 
            this.pnlStatsResults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.pnlStatsResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatsResults.Controls.Add(this.lblStatsRate);
            this.pnlStatsResults.Controls.Add(this.lblStatsRejected);
            this.pnlStatsResults.Controls.Add(this.lblStatsAccepted);
            this.pnlStatsResults.Controls.Add(this.lblStatsTotal);
            this.pnlStatsResults.Controls.Add(this.lblStatsResult);
            this.pnlStatsResults.Location = new System.Drawing.Point(420, 50);
            this.pnlStatsResults.Name = "pnlStatsResults";
            this.pnlStatsResults.Size = new System.Drawing.Size(370, 140);
            this.pnlStatsResults.TabIndex = 5;
            // 
            // lblStatsRate
            // 
            this.lblStatsRate.AutoSize = true;
            this.lblStatsRate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatsRate.Location = new System.Drawing.Point(15, 105);
            this.lblStatsRate.Name = "lblStatsRate";
            this.lblStatsRate.Size = new System.Drawing.Size(109, 23);
            this.lblStatsRate.TabIndex = 4;
            this.lblStatsRate.Text = "Процент: —";
            // 
            // lblStatsRejected
            // 
            this.lblStatsRejected.AutoSize = true;
            this.lblStatsRejected.Location = new System.Drawing.Point(15, 82);
            this.lblStatsRejected.Name = "lblStatsRejected";
            this.lblStatsRejected.Size = new System.Drawing.Size(123, 20);
            this.lblStatsRejected.TabIndex = 3;
            this.lblStatsRejected.Text = "✗ Отклонено: —";
            // 
            // lblStatsAccepted
            // 
            this.lblStatsAccepted.AutoSize = true;
            this.lblStatsAccepted.Location = new System.Drawing.Point(15, 60);
            this.lblStatsAccepted.Name = "lblStatsAccepted";
            this.lblStatsAccepted.Size = new System.Drawing.Size(107, 20);
            this.lblStatsAccepted.TabIndex = 2;
            this.lblStatsAccepted.Text = "✓ Принято: —";
            // 
            // lblStatsTotal
            // 
            this.lblStatsTotal.AutoSize = true;
            this.lblStatsTotal.Location = new System.Drawing.Point(15, 38);
            this.lblStatsTotal.Name = "lblStatsTotal";
            this.lblStatsTotal.Size = new System.Drawing.Size(70, 20);
            this.lblStatsTotal.TabIndex = 1;
            this.lblStatsTotal.Text = "Всего: —";
            // 
            // lblStatsResult
            // 
            this.lblStatsResult.AutoSize = true;
            this.lblStatsResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatsResult.Location = new System.Drawing.Point(15, 10);
            this.lblStatsResult.Name = "lblStatsResult";
            this.lblStatsResult.Size = new System.Drawing.Size(156, 20);
            this.lblStatsResult.TabIndex = 0;
            this.lblStatsResult.Text = "Ожидание запуска...";
            // 
            // pnlAnalysisProgress
            // 
            this.pnlAnalysisProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAnalysisProgress.Controls.Add(this.progressBarAnalysis);
            this.pnlAnalysisProgress.Controls.Add(this.lblRejectedCount);
            this.pnlAnalysisProgress.Controls.Add(this.lblAcceptedCount);
            this.pnlAnalysisProgress.Controls.Add(this.lblAnalysisProgress);
            this.pnlAnalysisProgress.Location = new System.Drawing.Point(10, 50);
            this.pnlAnalysisProgress.Name = "pnlAnalysisProgress";
            this.pnlAnalysisProgress.Size = new System.Drawing.Size(400, 140);
            this.pnlAnalysisProgress.TabIndex = 4;
            // 
            // progressBarAnalysis
            // 
            this.progressBarAnalysis.Location = new System.Drawing.Point(15, 55);
            this.progressBarAnalysis.Name = "progressBarAnalysis";
            this.progressBarAnalysis.Size = new System.Drawing.Size(370, 25);
            this.progressBarAnalysis.TabIndex = 3;
            // 
            // lblRejectedCount
            // 
            this.lblRejectedCount.AutoSize = true;
            this.lblRejectedCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRejectedCount.ForeColor = System.Drawing.Color.Red;
            this.lblRejectedCount.Location = new System.Drawing.Point(200, 100);
            this.lblRejectedCount.Name = "lblRejectedCount";
            this.lblRejectedCount.Size = new System.Drawing.Size(20, 23);
            this.lblRejectedCount.TabIndex = 2;
            this.lblRejectedCount.Text = "0";
            // 
            // lblAcceptedCount
            // 
            this.lblAcceptedCount.AutoSize = true;
            this.lblAcceptedCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAcceptedCount.ForeColor = System.Drawing.Color.Green;
            this.lblAcceptedCount.Location = new System.Drawing.Point(200, 80);
            this.lblAcceptedCount.Name = "lblAcceptedCount";
            this.lblAcceptedCount.Size = new System.Drawing.Size(20, 23);
            this.lblAcceptedCount.TabIndex = 1;
            this.lblAcceptedCount.Text = "0";
            // 
            // lblAnalysisProgress
            // 
            this.lblAnalysisProgress.AutoSize = true;
            this.lblAnalysisProgress.Location = new System.Drawing.Point(12, 15);
            this.lblAnalysisProgress.Name = "lblAnalysisProgress";
            this.lblAnalysisProgress.Size = new System.Drawing.Size(179, 20);
            this.lblAnalysisProgress.TabIndex = 0;
            this.lblAnalysisProgress.Text = "Обработано записей: —";
            // 
            // btnCancelAnalysis
            // 
            this.btnCancelAnalysis.BackColor = System.Drawing.Color.OrangeRed;
            this.btnCancelAnalysis.Enabled = false;
            this.btnCancelAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnCancelAnalysis.Location = new System.Drawing.Point(220, 10);
            this.btnCancelAnalysis.Name = "btnCancelAnalysis";
            this.btnCancelAnalysis.Size = new System.Drawing.Size(100, 32);
            this.btnCancelAnalysis.TabIndex = 3;
            this.btnCancelAnalysis.Text = "Отмена";
            this.btnCancelAnalysis.UseVisualStyleBackColor = false;
            this.btnCancelAnalysis.Click += new System.EventHandler(this.btnCancelAnalysis_Click);
            // 
            // btnAnalyzeStats
            // 
            this.btnAnalyzeStats.Location = new System.Drawing.Point(10, 10);
            this.btnAnalyzeStats.Name = "btnAnalyzeStats";
            this.btnAnalyzeStats.Size = new System.Drawing.Size(200, 32);
            this.btnAnalyzeStats.TabIndex = 2;
            this.btnAnalyzeStats.Text = "Запустить анализ";
            this.btnAnalyzeStats.Click += new System.EventHandler(this.btnAnalyzeStats_Click);
            // 
            // dgvCallHistory
            // 
            this.dgvCallHistory.AllowUserToAddRows = false;
            this.dgvCallHistory.AllowUserToDeleteRows = false;
            this.dgvCallHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCallHistory.Location = new System.Drawing.Point(6, 200);
            this.dgvCallHistory.Name = "dgvCallHistory";
            this.dgvCallHistory.ReadOnly = true;
            this.dgvCallHistory.RowHeadersWidth = 51;
            this.dgvCallHistory.RowTemplate.Height = 24;
            this.dgvCallHistory.Size = new System.Drawing.Size(790, 245);
            this.dgvCallHistory.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(700, 550);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(120, 35);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Выход";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // AsyncForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.ClientSize = new System.Drawing.Size(834, 600);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.Name = "AsyncForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Асинхронные операции АТС";
            this.tabControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.pnlAverageInfo.ResumeLayout(false);
            this.pnlAverageInfo.PerformLayout();
            this.pnlAverageResult.ResumeLayout(false);
            this.pnlAverageResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVector)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.pnlClockDisplay.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.pnlStatsResults.ResumeLayout(false);
            this.pnlStatsResults.PerformLayout();
            this.pnlAnalysisProgress.ResumeLayout(false);
            this.pnlAnalysisProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCallHistory)).EndInit();
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnExit;

        // Вкладка 1
        private System.Windows.Forms.DataGridView dgvVector;
        private System.Windows.Forms.Button btnCalculateAverage;
        private System.Windows.Forms.Button btnCancelAverage;
        private System.Windows.Forms.Panel pnlAverageResult;
        private System.Windows.Forms.Label lblAverageResult;
        private System.Windows.Forms.Label lblAverageResultLabel;
        private System.Windows.Forms.Panel pnlAverageInfo;
        private System.Windows.Forms.Label lblAverageProgress;
        private System.Windows.Forms.Label lblAverageCurrent;

        // Вкладка 2
        private System.Windows.Forms.Button btnClock;
        private System.Windows.Forms.Panel pnlClockDisplay;
        private System.Windows.Forms.Label lblClockTime;
        private System.Windows.Forms.Label lblClockDate;
        private System.Windows.Forms.Label lblClockStatus;

        // Вкладка 3
        private System.Windows.Forms.DataGridView dgvCallHistory;
        private System.Windows.Forms.Button btnAnalyzeStats;
        private System.Windows.Forms.Button btnCancelAnalysis;
        private System.Windows.Forms.Panel pnlAnalysisProgress;
        private System.Windows.Forms.Label lblAnalysisProgress;
        private System.Windows.Forms.Label lblAcceptedCount;
        private System.Windows.Forms.Label lblRejectedCount;
        private System.Windows.Forms.ProgressBar progressBarAnalysis;
        private System.Windows.Forms.Panel pnlStatsResults;
        private System.Windows.Forms.Label lblStatsResult;
        private System.Windows.Forms.Label lblStatsTotal;
        private System.Windows.Forms.Label lblStatsAccepted;
        private System.Windows.Forms.Label lblStatsRejected;
        private System.Windows.Forms.Label lblStatsRate;
        private System.Windows.Forms.Panel pnlClockIndicator;
    }
}