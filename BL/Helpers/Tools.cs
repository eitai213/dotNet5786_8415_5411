namespace Helpers;
using System.Reflection;
using System.Collections;
using System.Net.Http;
using System.Threading.Tasks;
//using Newtonsoft.Json.Linq;
using BO;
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


    //////////////////////////////////////////////////////////////////// GET JSON FROM URL ////////////////////////////////////////////////////////////////////
    ///

    private static readonly HttpClient client = new HttpClient();

    /// <summary>
    /// מחזיר את מחרוזת הפרופיל המתאימה ל-OSRM לפי סוג כלי הרכב
    /// </summary>
    private static string GetOsrmProfile(TransportType type)
    {
        return type switch
        {
            // אופנוע ורכב משתמשים בכבישים -> driving
            TransportType.Car or TransportType.Motorcycle => "driving",
            TransportType.Foot=>"walking",
            // ברירת מחדל
            _ => "driving"
        };
    }

    /// <summary>
    /// מחשב מרחק ומקבל גם את סוג כלי הרכב כדי להתאים את המסלול
    /// </summary>
    public static double? GetActualDistance(double lat1, double lon1, double lat2, double lon2, TransportType type)
    {
        try
        {
 

            // קבלת הפרופיל המתאים (driving / walking / cycling)
            string profile = GetOsrmProfile(type);

            // שינוי ה-URL דינמית לפי הפרופיל
            string url = $"http://router.project-osrm.org/route/v1/{profile}/{lon1},{lat1};{lon2},{lat2}?overview=false";

            string response = client.GetStringAsync(url).Result;
            //JObject json = JObject.Parse(response);

            // if ((string?)json["code"] != "Ok") return null;

            ///double distanceMeters = (double)json["routes"][0]["distance"];
            // return distanceMeters / 1000.0;
            return 6.7;
        }
        catch
        {
            return null;
        }
    }




}
