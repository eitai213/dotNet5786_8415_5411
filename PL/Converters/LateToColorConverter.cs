using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace PL.Converters
{
    public class LateToColorConverter : IValueConverter
    {
        /// <summary>
        /// Supports multiple bindings:
        /// 1) int (late count):
        ///    - default (Background-style): red if >0, Transparent otherwise
        ///    - ConverterParameter="Foreground": red if >0, dark text otherwise
        /// 2) BO.ScheduleStatus (Enum) or its string representation: maps to background colors
        /// 3) bool: true -> red, false -> Transparent (or dark text if Foreground)
        /// 4) whole object that exposes a ScheduleStatus property: the converter will extract it
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isForeground = parameter?.ToString()?.Equals("Foreground", StringComparison.OrdinalIgnoreCase) == true;

            // default brushes
            var defaultForeground = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E"));
            var alertForeground = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B93131"));

            if (value == null || value == DependencyProperty.UnsetValue)
                return isForeground ? defaultForeground : Brushes.Transparent;

            // late count (int)
            if (value is int lateCount)
            {
                if (isForeground)
                {
                    return lateCount > 0 ? alertForeground : defaultForeground;
                }
                return lateCount > 0 ? Brushes.LightCoral : Brushes.Transparent;
            }

            // boolean (convenience)
            if (value is bool b)
            {
                if (isForeground)
                {
                    return b ? alertForeground : defaultForeground;
                }
                return b ? Brushes.LightCoral : Brushes.Transparent;
            }

            // If value is a complex object that contains ScheduleStatus, extract it and re-run conversion
            var valueType = value.GetType();
            var prop = valueType.GetProperty("ScheduleStatus");
            if (prop != null)
            {
                var propValue = prop.GetValue(value);
                // avoid infinite recursion if property points to same value
                if (!ReferenceEquals(propValue, value))
                    return Convert(propValue, targetType, parameter, culture);
            }

            // Enum or string representation for ScheduleStatus
            try
            {
                string name = value.ToString() ?? string.Empty;

                switch (name.Trim())
                {
                    case string s when s.Equals("OnTime", StringComparison.OrdinalIgnoreCase):
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5F5E3")); // pale green
                    case string s when s.Equals("InRisk", StringComparison.OrdinalIgnoreCase):
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FCF3CF")); // pale yellow
                    case string s when s.Equals("Late", StringComparison.OrdinalIgnoreCase):
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FADBD8")); // pale red
                    default:
                        return isForeground ? defaultForeground : Brushes.Transparent;
                }
            }
            catch
            {
                return isForeground ? defaultForeground : Brushes.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
