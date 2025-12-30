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
        try
        {
            ResetDB();

            // הוספת שליחים לדוגמה
            s_dal.Courier.Create(new DO.Courier(
                id: 1001, name: "שליח 1", phone: "0501234567", email: "courier1@mail.com",
                password: "1234", isActive: true, maxDistance: 15,
                startTime: DateTime.Now.AddMonths(-6), OrderTypeVehcile: DO.TransportType.Motorcycle
            ));

            s_dal.Courier.Create(new DO.Courier(
                id: 1002, name: "שליח 2", phone: "0507654321", email: "courier2@mail.com",
                password: "abcd", isActive: true, maxDistance: 10,
                startTime: DateTime.Now.AddMonths(-3), OrderTypeVehcile: DO.TransportType.Bicycle
            ));

            // הוספת הזמנות לדוגמה
            s_dal.Order.Create(new DO.Order(0, DO.BurgerOrderType.doublePatty, "Double Burger",
                "תל אביב, דיזנגוף 100", 32.08, 34.78, "דני", "0500000001", 0.5, DateTime.Now.AddMinutes(-30)));

            s_dal.Order.Create(new DO.Order(0, DO.BurgerOrderType.Fries, "Large Fries",
                "הרצליה, בן גוריון 25", 32.16, 34.82, "מיכל", "0500000002", 0.3, DateTime.Now.AddMinutes(-20)));

            s_dal.Order.Create(new DO.Order(0, DO.BurgerOrderType.singlePatty, "Single Burger",
                "רמת גן, ביאליק 10", 32.07, 34.81, "אורן", "0500000003", 0.4, DateTime.Now.AddMinutes(-10)));
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Entity already exists during DB init", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Unexpected error during DB initialization", ex);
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
