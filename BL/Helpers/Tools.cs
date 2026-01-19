namespace Helpers;
using DalApi;
using System.Collections;
using System.Net.Http;
using System.Reflection;
using System.Text.Json; // לטיפול ב-JSON של התשובה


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


    // 1. שינוי החתימה ל-async Task והוספת הסיומת Async לשם המתודה [cite: 143-144, 612]
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, double?> _distanceCache = new();

    internal static async Task<double?> GetActualDistanceAsync(double? shopLat, double? shopLon, double? customerLat, double? customerLon, BO.TransportType transportType)
    {
        // If shop coordinates aren't provided, fetch them from DAL under lock (snapshot).
        if (shopLat == null || shopLon == null)
        {
            var dal = DalApi.Factory.Get;
            lock (AdminManager.BlMutex)
            {
                if (shopLat == null) shopLat = dal.Config.Latitude;
                if (shopLon == null) shopLon = dal.Config.Longtitude;
            }
        }

        if (shopLat == null || customerLat == null || customerLat == 0) return null;

        string profile = transportType switch
        {
            BO.TransportType.Foot => "walking",
            _ => "driving"
        };

        // עיגול ל-6 ספרות אחרי הנקודה - פותר את שגיאת InvalidUrl ומשפר את ה-Cache 
        double sLat = Math.Round(shopLat.Value, 6);
        double sLon = Math.Round(shopLon.Value, 6);
        double cLat = Math.Round(customerLat.Value, 6);
        double cLon = Math.Round(customerLon.Value, 6);

       // יצירת מפתח למטמון (Cache) 
        string cacheKey = $"{profile}_{sLat}_{sLon}_{cLat}_{cLon}";

        // המלצה חמה: אם קיים במטמון, החזר מיד ללא פנייה לרשת [cite: 171, 177]
        if (_distanceCache.TryGetValue(cacheKey, out var cachedDistance))
            return cachedDistance;

        string apiKey = "pk.592b4258472af2d086cfd92082edb4a6";
        // בניית URL תקין ללא overview במידת הצורך
        string url = $"https://us1.locationiq.com/v1/directions/{profile}/{sLon},{sLat};{cLon},{cLat}?key={apiKey}";
        try
        {
            var handler = new HttpClientHandler() { ServerCertificateCustomValidationCallback = (m, c, ch, e) => true };
            using (HttpClient client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Add("User-Agent", "TalBazBurgerApp");
                var response = await client.GetAsync(url).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    using (JsonDocument doc = JsonDocument.Parse(jsonString))
                    {
                        var routes = doc.RootElement.GetProperty("routes");
                        if (routes.GetArrayLength() > 0)
                        {
                            double distance = routes[0].GetProperty("distance").GetDouble() / 1000.0;

                           // שמירה במטמון למניעת חישוב כפול בעתיד [cite: 177, 178]
                            _distanceCache.TryAdd(cacheKey, distance);
                            return distance;
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
            // חזרה על החריגה כפי שנדרש בפרק 6ג [cite: 468]
            throw new Exception("שגיאת תקשורת בחישוב המרחק.");
        }

        return null;
    }
}
