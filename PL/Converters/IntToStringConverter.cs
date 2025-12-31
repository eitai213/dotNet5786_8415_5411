using System;
using System.Globalization;
using System.Windows.Data;

namespace PL.Converters
{
    public class IntToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is int i && i != 0 ? i.ToString(culture) : "";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var s = (value as string)?.Trim();
            if (string.IsNullOrEmpty(s)) return 0;
            return int.TryParse(s, NumberStyles.Integer, culture, out var i) ? i : 0;
        }
    }
}
