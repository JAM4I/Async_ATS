using System;
using System.Threading;
using System.Threading.Tasks;

namespace Async_ATS
{
    /// <summary>
    /// Статический класс, предоставляющий методы для асинхронной обработки данных
    /// </summary>
    public static class AsyncService
    {
        /// <summary>
        /// Метод №1 Асинхронно вычисляет среднее арифметическое элементов вектора
        /// </summary>
        /// <param name="vector">   Массив вещественных чисел</param>
        /// <param name="progress"> Объект для отчета о прогрессе (кортеж: обработано элементов, текущее среднее)</param>
        /// <param name="token">    Токен для отмены операции</param>
        /// <returns>Среднее арифметическое значение</returns>
        /// <exception cref="OperationCanceledException">Возникает при отмене операции через токен</exception>
        public static async Task<double> CalculateAverageAsync(
            double[] vector,
            IProgress<(int processed, double currentAvg)> progress = null,
            CancellationToken token = default)
        {
            double sum = 0;
            int count = vector.Length;

            for (int i = 0; i < count; i++)
            {
                token.ThrowIfCancellationRequested();
                sum += vector[i];

                if ((i + 1) % 3 == 0 || i == count - 1)
                {
                    await Task.Delay(200, token);

                    progress?.Report((i + 1, sum / (i + 1)));
                }
            }

            double average = count > 0 ? sum / count : 0;

            await Task.Delay(300, token);
            return average;
        }

        
        /// Метод №2 Отображение текущего системного времени
        /// </summary>
        /// <param name="progress">Объект для передачи строки времени в формате "HH:mm:ss   dd.MM.yyyy"</param>
        /// <param name="token">Токен для остановки часов</param>
        public static async Task RunSystemClockAsync(
            IProgress<string> progress,
            CancellationToken token = default)
        {
            while (!token.IsCancellationRequested)
            {
                string timeStr = DateTime.Now.ToString("HH:mm:ss   dd.MM.yyyy");
                progress?.Report(timeStr);
                try
                {
                    await Task.Delay(1000, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// Метод №3 Асинхронный анализ массива записей истории звонков
        /// </summary>
        /// <param name="callLog">Массив строк истории звонков</param>
        /// <param name="progress">Объект для отчета о прогрессе (кортеж: обработано, принято, отклонено)</param>
        /// <param name="token">Токен для отмены операции</param>
        /// <returns>Итоговая статистика (всего, принято, отклонено, процент успешных)</returns>
        public static async Task<(int total, int accepted, int rejected, double rate)> AnalyzeCallStatisticsAsync(
            string[] callLog,
            IProgress<(int processed, int accepted, int rejected)> progress = null,
            CancellationToken token = default)
        {
            await Task.Delay(300, token);
            int accepted = 0;
            int rejected = 0;

            for (int i = 0; i < callLog.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                if (callLog[i].Contains("Успешно") || callLog[i].Contains("Принят"))
                    accepted++;
                else
                    rejected++;
                await Task.Delay(100, token);
                progress?.Report((i + 1, accepted, rejected));
            }
            double rate = callLog.Length > 0 ?
                (double)accepted / callLog.Length * 100.0 : 0;
            return (callLog.Length, accepted, rejected, rate);
        }

        /// <summary>
        /// Генерация случайного вектора
        /// </summary>
        /// <param name="size">Размер генерируемого массива</param>
        /// <returns>Массив случайных чисел в диапазоне [0, 1000) с точностью 2 знака</returns>
        public static double[] GenerateRandomVector(int size)
        {
            var rnd = new Random();
            double[] vector = new double[size];

            for (int i = 0; i < size; i++)
                vector[i] = Math.Round(rnd.NextDouble() * 1000, 2);

            return vector;
        }

        /// <summary>
        /// Генерация истории звонков
        /// </summary>
        /// <param name="count">Количество записей для генерации</param>
        /// <returns>Массив строк истории звонков</returns>
        public static string[] GenerateTestCallHistory(int count)
        {
            var rnd = new Random();
            string[] statuses = { "Успешно", "Отклонено" };
            string[] types = { "Городской", "Региональный", "Межрегиональный", "Международный" };
            string[] history = new string[count];
            for (int i = 0; i < count; i++)
            {
                string status = statuses[rnd.Next(2)];
                string type = types[rnd.Next(4)];
                DateTime dt = DateTime.Now.AddDays(-rnd.Next(30)).AddHours(-rnd.Next(24));
                history[i] = $"[{dt:dd.MM HH:mm}] {type} — {status}";
            }

            return history;
        }
    }
}