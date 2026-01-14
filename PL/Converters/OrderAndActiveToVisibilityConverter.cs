using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PL.Converters
{
    public class OrderAndActiveToVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // values[0] הוא ה-CurrentOrder, values[1] הוא ה-IsActive
            bool hasOrder = values[0] != null;
            bool isActive = values[1] is bool b && b;

            // החזרת Visible רק אם שני התנאים מתקיימים
            return (hasOrder && isActive) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
        // ... ConvertBack לא ממומש
    }
}
