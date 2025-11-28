using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Graphic_Project_Reaction_Test
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _delayTimer = new DispatcherTimer();
        private Stopwatch _reactionStop = new Stopwatch();
        private List<double> _currentTrials;
        private List<double> _sessionAvg = new List<double>();
        private int _trialCount = 0;
        private const int MaxTrials = 5;
        public MainWindow(){
            InitializeComponent();
            _delayTimer.Tick += DelayTimer_Tick;
        }
        private void StartButton_Click(object sender, RoutedEventArgs e){
            StartButton.IsEnabled = false;
            StatsButton.IsEnabled = false;
            StartTrial();
        }
        private void StatsButton_Click(object sender, RoutedEventArgs e){
            if (_sessionAvg.Count == 0){
                MessageBox.Show("Нет завершённых сессий.", "Статистика", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var statistika = new System.Text.StringBuilder();
            statistika.AppendLine("Статистика по сессиям:");
            statistika.AppendLine();
            double first = _sessionAvg[0];
            for (int i = 0; i < _sessionAvg.Count; i++){
                double avg = _sessionAvg[i];
                string line = $"Сессия {i + 1}: {avg:F0} мс";
                if (i > 0){
                    double prev = _sessionAvg[i - 1];
                    double diff = prev - avg;
                    double percent = Math.Abs(diff) / prev * 100;
                    if (diff > 0)
                        line += $"  [улучшение: +{percent:F1}%]";
                    else if (diff < 0)
                        line += $"  [ухудшение: -{percent:F1}%]";
                    else
                        line += "  [без изменений]";
                }
                statistika.AppendLine(line);
            }
            double last = _sessionAvg[_sessionAvg.Count - 1];
            double totalDiff = first - last;
            double totalPercent = Math.Abs(totalDiff) / first * 100;
            statistika.AppendLine();
            if (totalDiff > 0)
                statistika.AppendLine($"Общий прогресс: улучшение на {totalPercent:F1}% (от первой сессии).");
            else if (totalDiff < 0)
                statistika.AppendLine($"Общий прогресс: ухудшение на {totalPercent:F1}% (от первой сессии).");
            else
                statistika.AppendLine("Общий прогресс: результаты стабильны.");

            MessageBox.Show(statistika.ToString(), "Статистика", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void DelayTimer_Tick(object sender, EventArgs e)
        {
            _delayTimer.Stop();
            TestScreen.Background = Brushes.LightGreen;
            InstructionText.Text = "Нажмите сейчас!";
            InstructionText.Foreground = Brushes.DarkGreen;
            _reactionStop.Restart();
        }
        private void StartTrial()
        {
            _trialCount++;
            InstructionText.Text = "Ожидайте...\nКогда экран станет зелёным — \nжмите как можно быстрее.";
            InstructionText.Foreground = Brushes.Black;
            TestScreen.Background = Brushes.LightCoral;
            InstructionText.Visibility = Visibility.Visible;
            Random rnd = new Random();
            int delayMs = rnd.Next(2000, 5001);
            _delayTimer.Interval = TimeSpan.FromMilliseconds(delayMs);
            _delayTimer.Start();
        }
        private void ShowResults()
        {
            double avg = _currentTrials.Average();
            _sessionAvg.Add(avg);

            string message = $"Сессия завершена.\nСреднее время реакции: {avg:F0} мс (из {MaxTrials} попыток).";
            if (_sessionAvg.Count >= 2)
            {
                double prev = _sessionAvg[_sessionAvg.Count - 2];
                double diff = prev - avg;
                double percent = Math.Abs(diff) / prev * 100;

                if (diff > 0)
                    message += $"\n\nПо сравнению с предыдущей сессией: улучшение на {percent:F1}%.";
                else if (diff < 0)
                    message += $"\n\nПо сравнению с предыдущей сессией: ухудшение на {percent:F1}%.";
                else
                    message += "\n\nРезультат совпадает с предыдущей сессией.";
            }
            MessageBox.Show(message, "Результат сессии", MessageBoxButton.OK, MessageBoxImage.Information);

            _currentTrials.Clear();
            _trialCount = 0;
            TestScreen.Background = Brushes.White;
            InstructionText.Visibility = Visibility.Collapsed;
            StartButton.IsEnabled = true;
            StatsButton.IsEnabled = true;
        }
        private void Window_MouseDown_1(object sender, MouseButtonEventArgs e){
            if (TestScreen.Background != Brushes.LightGreen) return;

            _reactionStop.Stop();
            double reactionMs = _reactionStop.Elapsed.TotalMilliseconds;
            if (_currentTrials == null)
                _currentTrials = new List<double>();
            _currentTrials.Add(reactionMs);

            InstructionText.Text = $"Время реакции: {reactionMs:F0} миллисекунд";
            InstructionText.Foreground = Brushes.DarkSlateGray;
            TestScreen.Background = new SolidColorBrush(Color.FromRgb(230, 255, 230)); 

            DispatcherTimer showTimer = new DispatcherTimer();
            showTimer.Interval = TimeSpan.FromSeconds(1);
            showTimer.Tick += (s, _) =>{
                showTimer.Stop();
                if (_trialCount < MaxTrials){
                    StartTrial();
                }
                else{
                    ShowResults();
                }
            };
            showTimer.Start();
        }
    }
}
