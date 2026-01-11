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


    public static async Task<(double lat, double lon)?> GetCoordinatesAsync(string address)
    {
        // הגדרת ה-HttpClient (עדיף להשתמש במופע סטטי אחד באפליקציה)
        using HttpClient client = new HttpClient();

        // חובה להוסיף User-Agent לפי חוקי OSM
        client.DefaultRequestHeaders.Add("User-Agent", "TalBazBurgerApp/1.0");

        try
        {
            // 1. בניית ה-URL עם הכתובת (קידוד התווים חשוב לכתובות בעברית)
            string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

            // 2. שליחת בקשת ה-GET
            string response = await client.GetStringAsync(url);

            // 3. פענוח ה-JSON שחזר
            using var doc = JsonDocument.Parse(response);
            var root = doc.RootElement;

            if (root.GetArrayLength() > 0)
            {
                // לוקחים את התוצאה הראשונה ברשימה
                var firstResult = root[0];
                double lat = double.Parse(firstResult.GetProperty("lat").GetString()!);
                double lon = double.Parse(firstResult.GetProperty("lon").GetString()!);

                return (lat, lon);
            }
        }
        catch (Exception ex)
        {
            // לפי כלל 1 ו-2: לא נזרוק סתם שגיאה, אלא ננהל אותה
            throw new Exception("לא ניתן היה למצוא את הקואורדינטות עבור הכתובת שהוזנה.", ex);
        }

        return null; // אם לא נמצאו תוצאות
    }


    internal static double? GetActualDistance(double? shopLat, double? shopLon, double? customerLat, double? customerLon, BO.TransportType transportType)
    {
        // חזרה ל-null אם אין קואורדינטות (כדי שלא יוצג 0 מטעה)
        if (shopLat == null || customerLat == null || customerLat == 0) return null;

        string apiKey = "pk.592b4258472af2d086cfd92082edb4a6";

        try
        {
            string profile = transportType switch
            {
                BO.TransportType.Foot => "walking",
                BO.TransportType.Bicycle => "cycling",
                _ => "driving"
            };

            string url = $"https://us1.locationiq.com/v1/directions/driving/{shopLon},{shopLat};{customerLon},{customerLat}?key={apiKey}&overview=false";

            // פתרון סופי לבעיית ה-SSL בדיבאגר
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
            };

            using (HttpClient client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Add("User-Agent", "TalBazBurgerApp");
                var response = Task.Run(() => client.GetAsync(url)).Result;

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = response.Content.ReadAsStringAsync().Result;
                    using (JsonDocument doc = JsonDocument.Parse(jsonString))
                    {
                        var routes = doc.RootElement.GetProperty("routes");
                        if (routes.GetArrayLength() > 0)
                        {
                            return routes[0].GetProperty("distance").GetDouble() / 1000.0;
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
            // עמידה בכלל מס' 2: הודעה ברורה בשפה אנושית
            throw new Exception("לא ניתן היה לחשב את המרחק עקב בעיית תקשורת. המרחק בטבלה יישאר ריק.");
        }

        return null; // אם ה-API נכשל, נחזיר null ולא 0
    }








}
