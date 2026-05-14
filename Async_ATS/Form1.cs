using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Async_ATS
{
    public partial class AsyncForm : Form
    {
        private CancellationTokenSource _ctsAverage;
        private CancellationTokenSource _ctsClock;
        private CancellationTokenSource _ctsAnalysis;
        private bool _isClockRunning = false;

        // Данные для таблиц
        private double[] _currentVector;
        private string[] _currentCallHistory;

        public AsyncForm()
        {
            MessageBox.Show("Лабораторная №6 по ООП. Медведев М, Бакуткин А. Асинхронное программирование\"АТС\".",
                "Введение в приложение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            InitializeComponent();
            SetupDataGridViews();
        }

        /// <summary>
        /// Начальная настройка таблиц
        /// </summary>
        private void SetupDataGridViews()
        {
            // Настройка таблицы вектора
            dgvVector.Columns.Clear();
            dgvVector.Columns.Add("Index", "№");
            dgvVector.Columns.Add("Value", "Значение");
            dgvVector.Columns[0].Width = 40;
            dgvVector.Columns[1].Width = 120;
            dgvVector.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVector.Columns[1].DefaultCellStyle.Format = "F2";
            dgvVector.ReadOnly = true;
            dgvVector.AllowUserToAddRows = false;
            dgvVector.AllowUserToDeleteRows = false;
            dgvVector.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Настройка таблицы истории звонков
            dgvCallHistory.Columns.Clear();
            dgvCallHistory.Columns.Add("DateTime", "Дата и время");
            dgvCallHistory.Columns.Add("Type", "Тип звонка");
            dgvCallHistory.Columns.Add("Status", "Статус");
            dgvCallHistory.Columns[0].Width = 140;
            dgvCallHistory.Columns[1].Width = 140;
            dgvCallHistory.Columns[2].Width = 100;
            dgvCallHistory.ReadOnly = true;
            dgvCallHistory.AllowUserToAddRows = false;
            dgvCallHistory.AllowUserToDeleteRows = false;
            dgvCallHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        #region Метод №1: Расчет среднего значения

        private async void btnCalculateAverage_Click(object sender, EventArgs e)
        {
            btnCalculateAverage.Enabled = false;
            btnCancelAverage.Enabled = true;
            lblAverageResult.Text = "Вычисление...";

            // Генерируем вектор и заполняем таблицу
            _currentVector = AsyncService.GenerateRandomVector(30);
            FillVectorTable(_currentVector);

            _ctsAverage = new CancellationTokenSource();
            var progress = new Progress<(int processed, double currentAvg)>(UpdateAverageProgress);

            try
            {
                double average = await AsyncService.CalculateAverageAsync(
                    _currentVector, progress, _ctsAverage.Token);

                lblAverageResult.Text = $"{average:F4}";
                lblAverageResult.ForeColor = Color.Green;
                SetVectorRowHighlight(-1); // Снимаем подсветку
            }
            catch (OperationCanceledException)
            {
                lblAverageResult.Text = "ОТМЕНЕНО";
                lblAverageResult.ForeColor = Color.OrangeRed;
                SetVectorRowHighlight(-1);
            }
            catch (Exception ex)
            {
                lblAverageResult.Text = $"Ошибка: {ex.Message}";
                lblAverageResult.ForeColor = Color.Red;
                SetVectorRowHighlight(-1);
            }
            finally
            {
                btnCalculateAverage.Enabled = true;
                btnCancelAverage.Enabled = false;
                _ctsAverage?.Dispose();
                _ctsAverage = null;
            }
        }

        /// <summary>
        /// Заполнение таблицы вектора
        /// </summary>
        private void FillVectorTable(double[] vector)
        {
            dgvVector.Rows.Clear();
            for (int i = 0; i < vector.Length; i++)
            {
                dgvVector.Rows.Add(i + 1, vector[i]);
            }
        }

        /// <summary>
        /// Обновление прогресса расчета среднего
        /// </summary>
        private void UpdateAverageProgress((int processed, double currentAvg) data)
        {
            lblAverageProgress.Text = $"Обработано: {data.processed}/{_currentVector.Length}";
            lblAverageCurrent.Text = $"Текущее среднее: {data.currentAvg:F4}";

            // Подсвечиваем текущую обработанную строку
            SetVectorRowHighlight(data.processed - 1);
        }

        /// <summary>
        /// Подсветка строки в таблице вектора
        /// </summary>
        private void SetVectorRowHighlight(int rowIndex)
        {
            foreach (DataGridViewRow row in dgvVector.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
            if (rowIndex >= 0 && rowIndex < dgvVector.Rows.Count)
            {
                dgvVector.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }

        private void btnCancelAverage_Click(object sender, EventArgs e)
        {
            _ctsAverage?.Cancel();
        }

        #endregion

        #region Метод №2: Системные часы

        private async void btnClock_Click(object sender, EventArgs e)
        {
            if (_isClockRunning)
            {
                _ctsClock?.Cancel();
                return;
            }
            _isClockRunning = true;
            btnClock.Text = "Остановить часы";
            pnlClockIndicator.BackColor = Color.LimeGreen;
            lblClockStatus.ForeColor = Color.LimeGreen;
            lblClockStatus.Text = "ЧАСЫ ЗАПУЩЕНЫ";
            _ctsClock = new CancellationTokenSource();

            var clockProgress = new Progress<string>(time =>
            {
                lblClockTime.Text = time.Substring(0, 8);
                lblClockDate.Text = time.Substring(11);    
            });

            try
            {
                await AsyncService.RunSystemClockAsync(clockProgress, _ctsClock.Token);
            }
            catch (OperationCanceledException){}
            finally
            {
                _isClockRunning = false;
                btnClock.Text = "Запустить часы";
                pnlClockIndicator.BackColor = Color.Gray;
                lblClockStatus.ForeColor = Color.Gray;
                lblClockStatus.Text = "ЧАСЫ ОСТАНОВЛЕНЫ";
                _ctsClock?.Dispose();
                _ctsClock = null;
            }
        }

        #endregion

        #region Метод №3: Анализ статистики звонков

        private async void btnAnalyzeStats_Click(object sender, EventArgs e)
        {
            btnAnalyzeStats.Enabled = false;
            btnCancelAnalysis.Enabled = true;
            ClearStatisticsDisplay();
            // Генерируем историю и заполняем таблицу
            _currentCallHistory = AsyncService.GenerateTestCallHistory(25);
            FillCallHistoryTable(_currentCallHistory);
            _ctsAnalysis = new CancellationTokenSource();
            var progress = new Progress<(int processed, int accepted, int rejected)>(UpdateAnalysisProgress);

            try
            {
                var result = await AsyncService.AnalyzeCallStatisticsAsync(
                    _currentCallHistory, progress, _ctsAnalysis.Token);

                DisplayStatisticsResult(result);
            }
            catch (OperationCanceledException)
            {
                lblStatsResult.Text = "ОТМЕНЕНО";
                lblStatsResult.ForeColor = Color.OrangeRed;
            }
            catch (Exception ex)
            {
                lblStatsResult.Text = $"Ошибка: {ex.Message}";
                lblStatsResult.ForeColor = Color.Red;
            }
            finally
            {
                btnAnalyzeStats.Enabled = true;
                btnCancelAnalysis.Enabled = false;
                _ctsAnalysis?.Dispose();
                _ctsAnalysis = null;
            }
        }

        private void FillCallHistoryTable(string[] history)
        {
            dgvCallHistory.Rows.Clear();
            foreach (var record in history)
            {
                // Формат: "[дд.ММ ЧЧ:мм] Тип — Статус"
                string clean = record.Trim('[', ']');
                int firstSpace = clean.IndexOf(' ');
                string dateTime = firstSpace > 0 ? clean.Substring(0, firstSpace + 6) : clean;
                string rest = firstSpace > 0 ? clean.Substring(firstSpace + 7) : clean;
                string[] parts = rest.Split(new[] { " — " }, StringSplitOptions.None);
                string type = parts.Length > 0 ? parts[0] : "?";
                string status = parts.Length > 1 ? parts[1] : "?";
                // Цвет строки в зависимости от статуса
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dgvCallHistory, dateTime, type, status);
                row.DefaultCellStyle.BackColor = status.Contains("Успешно") ?
                    Color.FromArgb(230, 255, 230) : Color.FromArgb(255, 230, 230);

                dgvCallHistory.Rows.Add(row);
            }
        }

        private void UpdateAnalysisProgress((int processed, int accepted, int rejected) data)
        {
            progressBarAnalysis.Value = (int)((double)data.processed / _currentCallHistory.Length * 100);
            lblAnalysisProgress.Text = $"Обработано записей: {data.processed}/{_currentCallHistory.Length}";
            lblAcceptedCount.Text = $"{data.accepted}";
            lblRejectedCount.Text = $"{data.rejected}";
        }

        private void DisplayStatisticsResult((int total, int accepted, int rejected, double rate) result)
        {
            lblStatsTotal.Text = $"Всего звонков: {result.total}";
            lblStatsAccepted.Text = $"✓ Принято: {result.accepted}";
            lblStatsRejected.Text = $"✗ Отклонено: {result.rejected}";
            lblStatsRate.Text = $"Процент успешных: {result.rate:F1}%";

            if (result.rate >= 70)
                lblStatsRate.ForeColor = Color.Green;
            else if (result.rate >= 40)
                lblStatsRate.ForeColor = Color.Orange;
            else
                lblStatsRate.ForeColor = Color.Red;

            lblStatsResult.Text = "АНАЛИЗ ЗАВЕРШЕН";
            lblStatsResult.ForeColor = Color.Green;
        }

        private void ClearStatisticsDisplay()
        {
            lblStatsTotal.Text = "";
            lblStatsAccepted.Text = "";
            lblStatsRejected.Text = "";
            lblStatsRate.Text = "";
            lblStatsResult.Text = "";
            lblAcceptedCount.Text = "0";
            lblRejectedCount.Text = "0";
            lblAnalysisProgress.Text = "Готово";
            progressBarAnalysis.Value = 0;
        }

        private void btnCancelAnalysis_Click(object sender, EventArgs e)
        {
            _ctsAnalysis?.Cancel();
        }
        #endregion

        private void btnExit_Click(object sender, EventArgs e)
        {
            _ctsClock?.Cancel();
            this.Close();
        }
    }
}