using BL;
using BO;
using DalApi;

namespace Helpers;

/// <summary>
/// מחלקת עזר פנימית לשכבת ה-BL.
/// מנהלת פעולות מערכת כלליות: איפוס, אתחול, תצורה ושעון.
/// </summary>
internal static class AdminManager
{

    internal static event Action? ClockUpdatedObservers;
    internal static event Action? ConfigUpdatedObservers;
    private static readonly IDal s_dal = Factory.Get;

    /// <summary>
    /// מאפס את בסיס הנתונים לקובצי XML ריקים ומחזיר את השעון להגדרות ברירת המחדל.
    /// </summary>
    internal static void ResetDB()
    {
        try
        {
            s_dal.Courier.DeleteAll();
            s_dal.Order.DeleteAll();
            s_dal.Delivery.DeleteAll();
            s_dal.Config.Reset();
        }
        catch (DO.DalXMLFileLoadCreateException ex)
        {
            throw new BlArgumentException("Failed to reset DB files", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Unexpected error during DB reset", ex);
        }
    }

    /// <summary>
    /// מאתחל את בסיס הנתונים בנתונים התחלתיים.
    /// ⚠️ לצורכי דוגמה בלבד – הנתונים כאן הם דמה (Demo).
    /// </summary>
    internal static void InitializeDB()
    {
        Random rand = new Random();
        try
        {
            ResetDB();

            // --- הוספת 20 שליחים לדוגמה ---
            for (int i = 1; i <= 20; i++)
            {
                // יצירת ID בן 9 ספרות החל מ-200000000
                int courierId = 200000000 + i;

                // יצירת מספר טלפון תקין (05********)
                string phone = $"05{rand.Next(10000000, 99999999)}";

                // בחירת סוג תחבורה אקראי
                DO.TransportType vehicle = (DO.TransportType)rand.Next(0, 3);

                s_dal.Courier.Create(new DO.Courier(
                    id: courierId,
                    name: $"CourierName{i}", // שם המכיל רק תווים
                    phone: phone,
                    email: $"courier{i}@gmail.com", // מייל תקין המסתיים ב-gmail
                    password: rand.Next(1000, 999999999).ToString(), // סיסמה רק ספרות באורך תקין
                    isActive: true,
                    maxDistance: rand.Next(5, 50),
                    startTime: DateTime.Now.AddMonths(-rand.Next(1, 12)),
                    OrderTypeVehcile: vehicle
                ));
            }

            // --- הוספת 20 הזמנות לדוגמה ---
            string[] cities = { "Tel Aviv", "Ramat Gan", "Herzliya", "Jerusalem", "Haifa" };
            string[] streets = { "Herzl", "Jabotinsky", "Ben Gurion", "Bialik", "Rothschild" };

            for (int j = 1; j <= 20; j++)
            {
                // בחירת נתונים אקראיים להזמנה
                DO.BurgerOrderType burgerType = (DO.BurgerOrderType)rand.Next(0, 3);
                string address = $"{cities[rand.Next(cities.Length)]}, {streets[rand.Next(streets.Length)]} {rand.Next(1, 150)}";
                string customerPhone = $"05{rand.Next(10000000, 99999999)}";

                // Use parameter names matching the existing DO.Order constructor
                s_dal.Order.Create(new DO.Order(
                    id: 0, // מזהה רץ ייווצר ב-DAL
                    orderType: burgerType,
                    orderVerbalDscription: $"Standard {burgerType} Order",
                    address: address,
                    latitude: 31.77292800513271 + rand.NextDouble(), // קואורדינטות באזור המרכז
                    longitude: 35.193179648396985 + rand.NextDouble(),
                    ordererFullName: $"Customer{j}",
                    ordererPhoneNumber: customerPhone,
                    orderTimeStart: DateTime.Now.AddMinutes(-rand.Next(10, 20))
                ));
            }
        }
        catch (DO.DalAlreadyExistException ex)
        {
            // חוק 2: המרה להודעה ברורה בשפה אנושית
            throw new BlAlreadyExistsException("חלק מהנתונים שנוצרו כבר קיימים במערכת. אנא נסה לאתחל שוב.", ex);
        }
        catch (Exception ex)
        {
            // חוק 1: תפיסת שגיאה כללית ומניעת קריסה
            throw new BlInvalidActionException($"חלה שגיאה לא צפויה בעת אתחול בסיס הנתונים: {ex.Message}", ex);
        }
    }

    internal static DateTime GetClock() => s_dal.Config.Clock;


    internal static void ForwardClock(TimeUnit unit)
    {
        try
        {
            DateTime newTime = s_dal.Config.Clock;
            newTime = unit switch
            {
                TimeUnit.MINUTE => newTime.AddMinutes(1),
                TimeUnit.HOUR => newTime.AddHours(1),
                TimeUnit.DAY => newTime.AddDays(1),
                TimeUnit.YEAR => newTime.AddYears(1),
                _ => newTime
            };
            CourierManager.PeriodicCouriersUpdates(s_dal.Config.Clock, newTime);
            s_dal.Config.Clock = newTime;

        }
        /// <summary>
        /// need to fix so it changes all propperties that depend on time
        /// </summary>

        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to update system clock", ex);
        }
            ConfigUpdatedObservers?.Invoke();
    }
    internal static BO.Config GetConfig()
    {
        try
        {
            return new BO.Config
            {
                BossId = s_dal.Config.bossId,
                BossPassword = s_dal.Config.bossPassword,
                CompanyAddress = s_dal.Config.companyAdress,
                Latitude = s_dal.Config.Latitude,
                Longitude = s_dal.Config.Longtitude,
                MaxAirDistance = s_dal.Config.MaxAirDistance,
                AverageCarSpeed = s_dal.Config.AvrageCarSpeed,
                AverageMCSpeed = s_dal.Config.AvrageMCSpeed,
                AverageBCSpeed = s_dal.Config.AvrageBCSpeed,
                AverageWalkSpeed = s_dal.Config.AvrageWalkSpeed,
                MaxTimeSupplyRange = s_dal.Config.MaxTimeSupllyRange,
                RiskRange = s_dal.Config.RiskRange,
                UnActiveTimeRange = s_dal.Config.UnActiveTimeRange
            };
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to read config", ex);
        }
    }

    internal static void SetConfig(BO.Config configuration) //stage 4
    {
        // כרגע בשינוי הגדרות התצורה, נעדכן רק את הערכים שהשתנו בפועל. לא משתמשים כרגע ב CONFIGCGANGED 
        bool configChanged = false; // stage 5

            if (s_dal.Config.bossId != configuration.BossId)
            {
                s_dal.Config.bossId = configuration.BossId;
                configChanged = true;
            }

            if (s_dal.Config.bossPassword != configuration.BossPassword)
            {
                s_dal.Config.bossPassword = configuration.BossPassword;
                configChanged = true;
            }

            if (s_dal.Config.companyAdress != configuration.CompanyAddress)
            {
                s_dal.Config.companyAdress = configuration.CompanyAddress;
                configChanged = true;
            }

            if (s_dal.Config.Latitude != configuration.Latitude)
            {
                s_dal.Config.Latitude = configuration.Latitude;
                configChanged = true;
            }

            if (s_dal.Config.Longtitude != configuration.Longitude)
            {
                s_dal.Config.Longtitude = configuration.Longitude;
                configChanged = true;
            }

            if (s_dal.Config.MaxAirDistance != configuration.MaxAirDistance)
            {
                s_dal.Config.MaxAirDistance = configuration.MaxAirDistance;
                configChanged = true;
            }

            if (s_dal.Config.AvrageCarSpeed != configuration.AverageCarSpeed)
            {
                s_dal.Config.AvrageCarSpeed = configuration.AverageCarSpeed;
                configChanged = true;
            }

            if (s_dal.Config.AvrageMCSpeed != configuration.AverageMCSpeed)
            {
                s_dal.Config.AvrageMCSpeed = configuration.AverageMCSpeed;
                configChanged = true;
            }

            if (s_dal.Config.AvrageBCSpeed != configuration.AverageBCSpeed)
            {
                s_dal.Config.AvrageBCSpeed = configuration.AverageBCSpeed;
                configChanged = true;
            }

            if (s_dal.Config.AvrageWalkSpeed != configuration.AverageWalkSpeed)
            {
                s_dal.Config.AvrageWalkSpeed = configuration.AverageWalkSpeed;
                configChanged = true;
            }

            if (s_dal.Config.MaxTimeSupllyRange != configuration.MaxTimeSupplyRange)
            {
                s_dal.Config.MaxTimeSupllyRange = configuration.MaxTimeSupplyRange;
                configChanged = true;
            }

            if (s_dal.Config.RiskRange != configuration.RiskRange)
            {
                s_dal.Config.RiskRange = configuration.RiskRange;
                configChanged = true;
            }

            if (s_dal.Config.UnActiveTimeRange != configuration.UnActiveTimeRange)
            {
                s_dal.Config.UnActiveTimeRange = configuration.UnActiveTimeRange;
                configChanged = true;
            }
             if(configChanged==true)
            ConfigUpdatedObservers?.Invoke();
    }

}
