    using Microsoft.VisualBasic;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using System.Windows;
    using System.Windows.Controls;
using System.Windows.Data;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Media.Effects;
    using System.Windows.Threading;



    namespace sikuru
    {
        public partial class MainWindow : Window
        {
            private DispatcherTimer timer;
            private TimeSpan sessionTime;
            private int currentSkillIndex = 0;

            public ObservableCollection<Skill> Skills { get; set; } = new();

            private Skill currentSkill;

            private const string SaveFilePath = "skills.json";

            private bool isCustomInputActive = false;
            private TextBox customTimeBox;



        public MainWindow()
            {
                InitializeComponent();

                Skills = new ObservableCollection<Skill>();
                DataContext = this;

                this.Loaded += MainWindow_Loaded;

                ProgressContainer.SizeChanged += ProgressContainer_SizeChanged;

                ProgressRoot.SizeChanged += ProgressRoot_SizeChanged;

                sessionTime = TimeSpan.Zero;

                LoadSkills();



                currentSkillIndex = 0;

                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;

                AddTimeSideButton.Click += AddTimeSideButton_Click;
                ResetSessionSideButton.Click += ResetSessionSideButton_Click;
                TogglePanelButton.Click += TogglePanelButton_Click;
                PrevSkillButton.Click += PrevSkillButton_Click;
                NextSkillButton.Click += NextSkillButton_Click;

                NoteTextBox.TextChanged += NoteTextBox_TextChanged;

                this.Closing += MainWindow_Closing;

            Console.WriteLine(Skills?.Count);
            Console.WriteLine(currentSkill?.Name);

            UpdateUI();

            }
        public class ColorConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is string hex)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom(hex);

                return Brushes.Gray;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
                => throw new NotImplementedException();
        }

        private void Timer_Tick(object? sender, EventArgs e)
            {
                sessionTime = sessionTime.Add(TimeSpan.FromSeconds(1));
                UpdateUI();
            }

            private void StartButton_Click(object sender, RoutedEventArgs e)
            {
                timer.Start();
            }

            private void StopButton_Click(object sender, RoutedEventArgs e)
            {
                timer.Stop();
            }

            private void AddTimeButton_Click(object sender, RoutedEventArgs e)
            {
                timer.Stop();

                currentSkill.AddTodayTime(sessionTime);

                sessionTime = TimeSpan.Zero;

                UpdateUI();
                SaveSkills();
            }

            private void ResetSessionButton_Click(object sender, RoutedEventArgs e)
            {
                timer.Stop();
                sessionTime = TimeSpan.Zero;
                UpdateUI();
            }

            private void UpdateUI()
            {
                if (currentSkill == null)
                    return;

                SkillTitleText.Text = currentSkill.Name;
                CurrentSkillText.Text = currentSkill.Name;

                TimerText.Text = sessionTime.ToString(@"hh\:mm\:ss");

                TimeSpan todayTime = currentSkill.GetTodayTime();


                double progressPercent = 0;

                if (currentSkill.DailyGoal.TotalSeconds > 0)
                {
                    progressPercent =
                        (todayTime.TotalSeconds / currentSkill.DailyGoal.TotalSeconds) * 100;
                }

                if (progressPercent > 100)
                    progressPercent = 100;

                double containerWidth = ProgressContainer.ActualWidth;
                double fillWidth = (progressPercent / 100.0) * containerWidth;

                if (fillWidth <= 0)
                {
                    ProgressFill.Visibility = Visibility.Collapsed;
                }
                else
                {
                    ProgressFill.Visibility = Visibility.Visible;
                    ProgressFill.Width = fillWidth;
                }



                TimeSpan remaining = currentSkill.DailyGoal - todayTime;

                if (remaining < TimeSpan.Zero)
                    remaining = TimeSpan.Zero;

                DonePercentText.Text = $"{progressPercent:F0}%";
                DoneTimeText.Text = FormatTime(todayTime);

                RemainingPercentText.Text = $"{100 - progressPercent:F0}%";
                RemainingTimeText.Text = FormatTime(remaining);


                TotalTimeText.Text =
                    $"{GetTotalSkillTime(currentSkill).TotalHours:F1} ч / 200 ч";

                DailyPlanText.Text =
                    $"{currentSkill.DailyGoal.TotalHours:F0} ч";

                WeekTimeText.Text = FormatTime(GetCurrentWeekTime(currentSkill));
                YesterdayTimeText.Text = FormatTime(GetYesterdayTime(currentSkill));

                if (NoteTextBox.Text != currentSkill.Note)
                {
                    NoteTextBox.Text = currentSkill.Note;
                }

                UpdateMotivationText();
            }

            private void SaveSkills()
            {
                string json = JsonSerializer.Serialize(Skills, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(SaveFilePath, json);
            }

            private void LoadSkills()
            {
                if (File.Exists(SaveFilePath))
                {
                    string json = File.ReadAllText(SaveFilePath);
                    var loaded = JsonSerializer.Deserialize<List<Skill>>(json) ?? new();

                    Skills.Clear();
                    foreach (var s in loaded)
                        Skills.Add(s);
                }

                if (Skills.Count > 0)
                {
                    currentSkillIndex = 0;
                    currentSkill = Skills[0];
                }
            }


            private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
                {
                    SaveSkills();
                }

            private void AddSkillButton_Click(object sender, RoutedEventArgs e)
            {
                string skillName = Interaction.InputBox(
                    "Введите название навыка:",
                    "Новый навык",
                    "");

                if (string.IsNullOrWhiteSpace(skillName))
                    return;

                string hoursInput = Interaction.InputBox(
                    "Введите план на день (в часах):",
                    "План",
                    "1");

                if (!double.TryParse(hoursInput, out double hours) || hours <= 0)
                {
                    MessageBox.Show("Нужно ввести число больше 0");
                    return;
                }

                Skill newSkill = new Skill(skillName, TimeSpan.FromHours(hours));

                Skills.Add(newSkill);
                currentSkill = newSkill;
                currentSkillIndex = Skills.Count - 1;
                UpdateUI();
                SaveSkills();

            }

            private void NoteTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
            {
                if (currentSkill != null)
                {
                    currentSkill.Note = NoteTextBox.Text;
                    SaveSkills();
                }
            }


            private void UpdateMotivationText()
            {
                TimeSpan todayTime = currentSkill.GetTodayTime();
                double progress =
                    todayTime.TotalSeconds / currentSkill.DailyGoal.TotalSeconds;

                if (todayTime == TimeSpan.Zero)
                {
                    MotivationText.Text = "Сегодня ещё не начинали. Сделай хотя бы 10 минут.";
                }
                else if (progress < 0.5)
                {
                    MotivationText.Text = "Хорошее начало. Продолжай в том же духе.";
                }
                else if (progress < 1)
                {
                    MotivationText.Text = "Осталось немного до цели на день.";
                }
                else
                {
                    MotivationText.Text = "Отличная работа. План на сегодня выполнен.";
                }
            }

            private bool isPanelOpen = false;

            private void TogglePanelButton_Click(object sender, RoutedEventArgs e)
            {
                if (isPanelOpen)
                {
                    ClosePanel();
                }
                else
                {
                    OpenPanel();
                }
            }

            private void OpenPanel()
            {
                SidePanel.Visibility = Visibility.Visible;
                OverlayBackground.Visibility = Visibility.Visible;
                isPanelOpen = true;
            }

            private void ClosePanel()
            {
                SidePanel.Visibility = Visibility.Collapsed;
                OverlayBackground.Visibility = Visibility.Collapsed;
                isPanelOpen = false;
            }

            private void OverlayBackground_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            {
                ClosePanel();
            }

            private void PrevSkillButton_Click(object sender, RoutedEventArgs e)
            {
                if (Skills.Count == 0) return;

                currentSkillIndex--;
                if (currentSkillIndex < 0) currentSkillIndex = Skills.Count - 1;

                currentSkill = Skills[currentSkillIndex];
                sessionTime = TimeSpan.Zero;
                timer.Stop();
                UpdateUI();
            }

            private void NextSkillButton_Click(object sender, RoutedEventArgs e)
            {
                if (Skills.Count == 0) return;

                currentSkillIndex++;

                if (currentSkillIndex >= Skills.Count)
                    currentSkillIndex = 0;

                currentSkill = Skills[currentSkillIndex];
                sessionTime = TimeSpan.Zero;
                timer.Stop();
                UpdateUI();

        }

            private TimeSpan GetTotalSkillTime(Skill skill)
            {
                TimeSpan total = TimeSpan.Zero;

                foreach (var day in skill.DailyHistory.Values)
                {
                    total += day;
                }

                return total;
            }

            private TimeSpan GetCurrentWeekTime(Skill skill)
            {
                TimeSpan total = TimeSpan.Zero;

                for (int i = 0; i < 7; i++)
                {
                    string key = DateTime.Today.AddDays(-i).ToString("yyyy-MM-dd");

                    if (skill.DailyHistory.ContainsKey(key))
                        total += skill.DailyHistory[key];
                }

                return total;
            }

            private TimeSpan GetYesterdayTime(Skill skill)
            {
                string key = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");

                if (skill.DailyHistory.ContainsKey(key))
                    return skill.DailyHistory[key];

                return TimeSpan.Zero;
            }

            private string FormatTime(TimeSpan time)
            {
                return $"{(int)time.TotalHours} ч {time.Minutes} мин";
            }



            private void SkillButton_Click(object sender, RoutedEventArgs e)
            {
                if (sender is Button btn && btn.Tag is Skill skill)
                {
                    currentSkill = skill;
                    currentSkillIndex = Skills.IndexOf(skill);
                    sessionTime = TimeSpan.Zero;
                    timer.Stop();
                    UpdateUI();
                }
            }

            // Быстрые кнопки
            private void QuickAddButton_Click(object sender, RoutedEventArgs e)
            {
                if (sender is Button btn)
                {
                    int minutes = btn.Content.ToString().Replace(" мин", "") switch
                    {
                        "15" => 15,
                        "30" => 30,
                        "60" => 60,
                        _ => 0
                    };
                    currentSkill.AddTodayTime(TimeSpan.FromMinutes(minutes));
                    UpdateUI();
                    SaveSkills();
                }
            }

            // Секундомер: старт/стоп + иконка
            private bool stopwatchRunning = false;

        private void StopwatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!stopwatchRunning)
            {
                timer.Start();
                stopwatchRunning = true;

                StopwatchIcon.Source = new Uri("Icons/pause-circle.svg", UriKind.Relative);

                StopwatchLabel.Visibility = Visibility.Collapsed;
                TimerText.Visibility = Visibility.Visible;

                AddTimeSideButton.Visibility = Visibility.Collapsed;
                ResetSessionSideButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                timer.Stop();
                stopwatchRunning = false;

                StopwatchIcon.Source = new Uri("Icons/play-circle.svg", UriKind.Relative);

                AddTimeSideButton.Visibility = Visibility.Visible;
                ResetSessionSideButton.Visibility = Visibility.Visible;
            }
        }
        // Левая кнопка "Добавить"
        private void AddTimeSideButton_Click(object sender, RoutedEventArgs e)
            {
                currentSkill.AddTodayTime(sessionTime);
                sessionTime = TimeSpan.Zero;

            
            UpdateUI();
                SaveSkills();

                // Сбрасываем состояние секундомера
                stopwatchRunning = false;
                AddTimeSideButton.Visibility = Visibility.Collapsed;
                ResetSessionSideButton.Visibility = Visibility.Collapsed;

                StopwatchLabel.Visibility = Visibility.Visible;
                TimerText.Visibility = Visibility.Collapsed;

            
        }

            // Правая кнопка "Сброс"
            private void ResetSessionSideButton_Click(object sender, RoutedEventArgs e)
            {
                sessionTime = TimeSpan.Zero;

            UpdateUI();

                stopwatchRunning = false;

                StopwatchLabel.Visibility = Visibility.Visible;
                TimerText.Visibility = Visibility.Collapsed;

                AddTimeSideButton.Visibility = Visibility.Collapsed;
                ResetSessionSideButton.Visibility = Visibility.Collapsed;

            
        }



            private bool progressVisible = false;

            private void DayProgressBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            {
                progressVisible = !progressVisible;

                DoneProgressPanel.Visibility = progressVisible ? Visibility.Visible : Visibility.Collapsed;
                RemainingProgressPanel.Visibility = progressVisible ? Visibility.Visible : Visibility.Collapsed;

                if (progressVisible)
                {
                    UpdateProgressBarText();
                }
            }

            private void UpdateProgressBarText()
            {
                if (currentSkill == null) return;

                TimeSpan todayTime = currentSkill.GetTodayTime();
                double progressPercent = 0;

                if (currentSkill.DailyGoal.TotalSeconds > 0)
                    progressPercent = todayTime.TotalSeconds / currentSkill.DailyGoal.TotalSeconds;

                if (progressPercent > 1) progressPercent = 1;

                // Динамическая ширина заливки
                double totalWidth = ProgressContainer.ActualWidth;
                ProgressFill.Width = totalWidth * progressPercent;

                // Левый текст
                DonePercentText.Text = $"{(int)(progressPercent * 100)}%";
                DoneTimeText.Text = $"{(int)todayTime.TotalHours} ч {todayTime.Minutes} мин";

                // Правый текст
                double remainingPercent = 1 - progressPercent;
                TimeSpan remainingTime = currentSkill.DailyGoal - todayTime;
                if (remainingTime < TimeSpan.Zero) remainingTime = TimeSpan.Zero;

                RemainingPercentText.Text = $"{(int)(remainingPercent * 100)}%";
                RemainingTimeText.Text = $"{(int)remainingTime.TotalHours} ч {remainingTime.Minutes} мин";
            }

            private void MainWindow_Loaded(object sender, RoutedEventArgs e)
            {
                UpdateUI();
            }

        private void CustomAddButton_Click(object sender, RoutedEventArgs e)
        {
            if (isCustomInputActive)
                return;

            isCustomInputActive = true;

            customTimeBox = new TextBox
            {
                FontSize = 12,
                Padding = new Thickness(0),
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                Foreground = Brushes.White,

                VerticalAlignment = VerticalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Center
            };

            // ✔ фильтр только цифр
            customTimeBox.PreviewTextInput += (s, ev) =>
            {
                ev.Handled = !ev.Text.All(char.IsDigit);
            };


            // blur фон
            var blurLayer = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromArgb(160, 90, 122, 222)),
                Effect = new BlurEffect { Radius = 8 }
            };

            // контент
            var contentLayer = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromArgb(160, 90, 122, 222)),
                Child = customTimeBox
            };

            var grid = new Grid
            {
                Width = 100,
                Height = 40
            };

            grid.Children.Add(blurLayer);
            grid.Children.Add(contentLayer);

            CustomAddButton.Content = grid;

            // ✔ ВАЖНО — один раз и правильно
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                Keyboard.Focus(customTimeBox);
                customTimeBox.SelectAll();
            }));

            customTimeBox.KeyDown += CustomTimeBox_KeyDown;
        }


        private void CustomTimeBox_LostFocus(object sender, RoutedEventArgs e)
            {
                ResetCustomButton();
            }


            private void CustomTimeBox_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape)
                {
                    ResetCustomButton();
                    return;
                }

            if (e.Key == Key.Enter)
            {
                if (int.TryParse(customTimeBox.Text, out int minutes) && minutes > 0)
                {
                    currentSkill.AddTodayTime(TimeSpan.FromMinutes(minutes));
                    UpdateUI();
                    SaveSkills();
                }

                ResetCustomButton();
            }
        }

            private void ResetCustomButton()
            {
                CustomAddButton.Content = "Другое (мин)";
                isCustomInputActive = false;
            }
        private void ProgressContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var r = 24;

            ProgressRoot.Clip = new RectangleGeometry(
                new Rect(0, 0, ProgressRoot.ActualWidth, ProgressRoot.ActualHeight),
                r, r);
        }
        private void ProgressRoot_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ProgressRoot.Clip = new RectangleGeometry(
                new Rect(0, 0, ProgressRoot.ActualWidth, ProgressRoot.ActualHeight),
                24, 24);
        }


    }
    }