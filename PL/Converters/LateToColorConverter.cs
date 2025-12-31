
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PL.Converters
{
    public class LateToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // אם מספר האיחורים גדול מ-0, צבע אדום, אחרת שחור
            if (value is int late && late > 0) return Brushes.Red;
            return Brushes.Black;
        }

        // התיקון: הוספת הפרמטרים בסוגריים
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}