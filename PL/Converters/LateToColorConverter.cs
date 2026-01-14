using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PL.Converters
{
    public class LateToColorConverter : IValueConverter
    {
        /// <summary>
        /// Converts several possible input types to a row background Brush:
        /// - int (late count): red if >0, transparent otherwise
        /// - BO.ScheduleStatus (or its name as string): maps OnTime/InRisk/Late to distinct row background colors
        /// - bool: true -> red, false -> transparent
        /// Fallback: Transparent.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // defensive checks
            if (value == null || value == System.Windows.DependencyProperty.UnsetValue)
                return Brushes.Transparent;

            // late count (int)
            if (value is int lateCount)
                return lateCount > 0 ? Brushes.LightCoral : Brushes.Transparent;

            // boolean (convenience)
            if (value is bool b)
                return b ? Brushes.LightCoral : Brushes.Transparent;

            // ScheduleStatus enum (BO.ScheduleStatus) or its string representation
            try
            {
                // handle enum value if passed directly
                if (value.GetType().Name == "ScheduleStatus" || value is Enum)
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
                            return Brushes.Transparent;
                    }
                }
            }
            catch
            {
                // fallthrough to default
            }

            // string names (in case binding supplies a string)
            if (value is string sVal)
            {
                switch (sVal)
                {
                    case "OnTime":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5F5E3"));
                    case "InRisk":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FCF3CF"));
                    case "Late":
                        return (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FADBD8"));
                    default:
                        return Brushes.Transparent;
                }
            }

            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}