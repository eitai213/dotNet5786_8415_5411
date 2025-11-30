using System.Collections;
using System.Reflection;

namespace Helpers; 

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
}