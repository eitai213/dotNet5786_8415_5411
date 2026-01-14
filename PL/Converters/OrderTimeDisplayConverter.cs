using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace PL.Converters
{
    public class OrderTimeDisplayConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // בדיקת תקינות למניעת קריסות (חוק מס' 1)
            if (values == null || values.Length < 3 || values.Any(v => v == DependencyProperty.UnsetValue || v == null))
                return "";

            var status = (BO.OrderStatus)values[0];
            var timeRemaining = values[1].ToString(); // או פורמט של double/TimeSpan
            var scheduleStatus = values[2].ToString(); // OnTime / Late

            // לוגיקה לפי הבקשה שלך:
            // אם ההזמנה פתוחה או בתהליך - מציגים את הזמן
            if (status == BO.OrderStatus.Open || status == BO.OrderStatus.InProgress)
            {
                return timeRemaining;
            }

            // אם ההזמנה הסתיימה (Delivered/Refused) - מציגים רק OnTime/Late
            return scheduleStatus;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
