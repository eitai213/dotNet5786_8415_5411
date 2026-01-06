using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PL.Converters
{
    /// <summary>
    /// Converts "not-null" to Visible and null/empty/UnsetValue to Collapsed.
    /// Supports an optional converter parameter "Invert" to invert behavior.
    /// </summary>
    public class NotNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // treat UnsetValue and null as "no value"
            if (value == DependencyProperty.UnsetValue || value == null)
                return Visibility.Collapsed;

            // treat empty strings as "no value"
            if (value is string s && string.IsNullOrWhiteSpace(s))
                return Visibility.Collapsed;

            // treat boolean specially (true => Visible, false => Collapsed)
            if (value is bool b)
            {
                var vis = b ? Visibility.Visible : Visibility.Collapsed;
                return IsInverted(parameter) ? Invert(vis) : vis;
            }

            // any other non-null object -> Visible
            var result = Visibility.Visible;
            return IsInverted(parameter) ? Invert(result) : result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();

        private static bool IsInverted(object? parameter) =>
            parameter is string p && p.Equals("Invert", StringComparison.OrdinalIgnoreCase);

        private static Visibility Invert(Visibility v) => v == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    }
}