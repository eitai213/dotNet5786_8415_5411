using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace PL.Converters
{
    public class OrderTimeDisplayConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // defensive checks
            if (values == null || values.Length < 3 || values.Any(v => v == DependencyProperty.UnsetValue || v == null))
                return "";

            // value[0] expected: BO.OrderStatus (enum)
            if (!(values[0] is BO.OrderStatus status))
                return "";

            // value[1] expected: TimeRemaining.TotalMinutes (double) or string parseable to double
            double minutes;
            if (values[1] is double d) minutes = d;
            else
            {
                var s = values[1]?.ToString() ?? "";
                if (!double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out minutes))
                {
                    // fallback: try current culture
                    if (!double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, culture, out minutes))
                        minutes = 0;
                }
            }

            // value[2] schedule status (OnTime/InRisk/Late)
            string scheduleStatus = values[2]?.ToString() ?? "";

            // If order is open or in progress
            if (status == BO.OrderStatus.Open || status == BO.OrderStatus.InProgress)
            {
                // If time remaining is negative -> show "Late"
                if (!double.IsNaN(minutes) && !double.IsInfinity(minutes) && minutes < 0)
                    return BO.ScheduleStatus.Late.ToString();

                // Otherwise show remaining minutes formatted to 2 decimals (invariant culture)
                return minutes.ToString("F2", CultureInfo.InvariantCulture);
            }

            // Otherwise show schedule status
            return scheduleStatus;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
