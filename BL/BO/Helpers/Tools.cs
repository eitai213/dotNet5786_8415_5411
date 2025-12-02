namespace BO.Helpers;
using System.Reflection;
using System.Collections;

internal static class Tools
{
    /// <summary>
    /// מתודת הרחבה גנרית המייצרת מחרוזת המכילה את כל מאפייני האובייקט וערכיהם.
    /// יודעת להיכנס לעומק גם במקרה של רשימות (IEnumerable).
    /// </summary>
    public static string ToStringProperty<T>(this T t)
    {
        // אם האובייקט ריק, נחזיר מחרוזת ריקה
        if (t == null) return "";

        string str = "";

        // שימוש ב-Reflection כדי לקבל את סוג האובייקט ואת רשימת המאפיינים (Properties) שלו
        PropertyInfo[] propertyInfos = t.GetType().GetProperties();

        str += $"\n--- {t.GetType().Name} Details ---\n";

        // עוברים על כל מאפיין ומאפיין באובייקט
        foreach (PropertyInfo propertyInfo in propertyInfos)
        {
            // שליפת הערך הנוכחי של המאפיין מתוך האובייקט t
            var value = propertyInfo.GetValue(t, null);

            string strValue = "";

            // בדיקה מיוחדת: האם המאפיין הוא רשימה/אוסף?
            // (אנו בודקים שהוא יורש מ-IEnumerable, אבל שהוא לא מחרוזת רגילה)
            if (value is not string && value is IEnumerable items)
            {
                strValue += "\n   [";
                foreach (var item in items)
                {
                    strValue += "\n\t" + item.ToString(); // הדפסת כל איבר ברשימה
                }
                strValue += "\n   ]";
            }
            else
            {
                // אם זה סתם שדה רגיל (מספר, טקסט, תאריך), נמיר אותו לסטרינג
                strValue = value?.ToString() ?? "null";
            }

            // הוספת שם המאפיין והערך שלו למחרוזת הסופית
            str += $"{propertyInfo.Name,-20}: {strValue}\n";
        }

        return str;
    }

    /// <summary>
    /// מחשבת את המרחק האווירי בקילומטרים בין שתי נקודות (Latitude, Longitude)
    /// לפי נוסחת Haversine.
    /// </summary>
    internal static double GetDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // רדיוס כדור הארץ בק"מ
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double angle) => angle * Math.PI / 180.0;
}
