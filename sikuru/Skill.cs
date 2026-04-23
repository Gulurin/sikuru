using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System;
using System.Globalization;



namespace sikuru
{
    public class Skill
    {
        public string Name { get; set; }

        public Dictionary<string, TimeSpan> DailyHistory { get; set; }

        public TimeSpan DailyGoal { get; set; }

        public string Note { get; set; }

        public string ColorHex { get; set; }

        public Skill()
        {
            Name = "";
            DailyHistory = new Dictionary<string, TimeSpan>();
            DailyGoal = TimeSpan.Zero;
            Note = "";
            ColorHex = GetRandomColor();
        }
        private string GetRandomColor()
        {
            var colors = new[]
            {
        "#E57373",
        "#81C784",
        "#64B5F6",
        "#FFB74D",
        "#BA68C8",
        "#4FC3F7",
        "#FFD54F"
    };

            return colors[new Random().Next(colors.Length)];
        }

        public Skill(string name, TimeSpan dailyGoal)
        {
            Name = name;
            DailyGoal = dailyGoal;
            DailyHistory = new Dictionary<string, TimeSpan>();
            Note = "";
        }

        public TimeSpan GetTodayTime()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            if (DailyHistory.ContainsKey(today))
                return DailyHistory[today];

            return TimeSpan.Zero;
        }

        public void AddTodayTime(TimeSpan time)
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            if (!DailyHistory.ContainsKey(today))
                DailyHistory[today] = TimeSpan.Zero;

            DailyHistory[today] += time;
        }

        public override string ToString()
        {
            return Name;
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
    }
}


