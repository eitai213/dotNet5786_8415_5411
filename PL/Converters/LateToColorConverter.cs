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
        /// 2) BO.ScheduleStatus (or string): maps to background colors
        /// 3) bool: true -> red, false -> Transparent (or dark text if Foreground)
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isForeground = parameter?.ToString()?.Equals("Foreground", StringComparison.OrdinalIgnoreCase) == true;

            if (value == null || value == DependencyProperty.UnsetValue)
                return isForeground ? (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E")) : Brushes.Transparent;

            // late count (int)
            if (value is int lateCount)
            {
                if (isForeground)
                {
                    // ✅ For text: show normal color for 0, red for >0
                    return lateCount > 0
                        ? (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B93131"))
                        : (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E"));
                }

                // ✅ For background: keep previous behavior
                return lateCount > 0 ? Brushes.LightCoral : Brushes.Transparent;
            }

            // boolean (convenience)
            if (value is bool b)
            {
                if (isForeground)
                {
                    return b
                        ? (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B93131"))
                        : (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E"));
                }
                return b ? Brushes.LightCoral : Brushes.Transparent;
            }

            // ScheduleStatus enum (BO.ScheduleStatus) or its string representation
            try
            {
                var name = value.ToString();

                switch (name)
                {
                    case "OnTime":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5F5E3")); // pale green
                    case "InRisk":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FCF3CF")); // pale yellow
                    case "Late":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FADBD8")); // pale red
                    default:
                        return isForeground
                            ? (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E"))
                            : Brushes.Transparent;
                }
            }
            catch
            {
                return isForeground
                    ? (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223A5E"))
                    : Brushes.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
