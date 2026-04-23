using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace sikuru
{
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