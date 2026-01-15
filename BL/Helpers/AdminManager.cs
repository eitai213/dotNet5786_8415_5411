using System;
using System.Collections.Generic;
using System.Linq;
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
    /// 
    /// Fix: ensure created order IDs are collected and closed deliveries get a non-null end time
    /// so processing time is computed correctly in BL.
    /// </summary>
    internal static void InitializeDB()
    {
        Random rand = new Random();
        try
        {
            ResetDB();

            // --- 1. הוספת לפחות 20 שליחים (דרישה: image_18b747.png) ---
            List<int> courierIds = new();
            for (int i = 1; i <= 20; i++)
            {
                int cId = 200000000 + i;
                courierIds.Add(cId);
                string phone = $"05{rand.Next(10000000, 99999999)}";
                // הבטחת כיסוי של כל סוגי התחבורה
                DO.TransportType vehicle = (DO.TransportType)(i % 3);

                s_dal.Courier.Create(new DO.Courier(
                    id: cId,
                    name: $"CourierName{i}",
                    phone: phone,
                    email: $"courier{i}@gmail.com",
                    password: rand.Next(1000, 99999).ToString(),
                    isActive: rand.NextDouble() > 0.1, // רובם פעילים
                    maxDistance: rand.Next(10, 50),
                    startTime: DateTime.Now.AddMonths(-rand.Next(1, 12)),
                    OrderTypeVehcile: vehicle
                ));
            }

            // --- 2. הוספת לפחות 50 הזמנות (דרישה: image_18b747.png) ---
            string[] cities = { "Tel Aviv", "Ramat Gan", "Herzliya", "Jerusalem", "Haifa" };
            List<int> orderIds = new();

            for (int j = 1; j <= 50; j++)
            {
                DO.BurgerOrderType burgerType = (DO.BurgerOrderType)rand.Next(1, 3);
                string address = $"{cities[rand.Next(cities.Length)]}, Street {rand.Next(1, 100)}";

                // יצירת הזמנה (Id אוטומטי ב-DAL)
                s_dal.Order.Create(new DO.Order(
                    id: 0,
                    orderType: burgerType,
                    orderVerbalDscription: $"Order #{j} - {burgerType}",
                    address: address,
                    latitude: 31.7 + rand.NextDouble() * 0.01,
                    longitude: 35.1 + rand.NextDouble() * 0.01,
                    ordererFullName: $"Customer {j}",
                    ordererPhoneNumber: $"05{rand.Next(10000000, 99999999)}",
                    orderTimeStart: s_dal.Config.Clock.AddMinutes(-rand.Next(1, 72))
                ));

                // read back the created id and add to orderIds (robust across DAL implementations)
                var allOrders = s_dal.Order.ReadAll();
                if (allOrders.Any())
                {
                    int createdOrderId = allOrders.Max(o => o.Id);
                    orderIds.Add(createdOrderId);
                }
            }

            // --- 3. יצירת משלוחים לשינוי סטטוסים (דרישה: image_18b780.png) ---
            // ניקח עד 30 הזמנות ונהפוך אותן ל"בטיפול" או "סגורות"
            int deliveriesToCreate = Math.Min(30, orderIds.Count);
            for (int k = 0; k < deliveriesToCreate; k++)
            {
                int currentOrderId = orderIds[k];
                int randomCourierId = courierIds[rand.Next(courierIds.Count)];
                DateTime startTime = DateTime.Now.AddMinutes(-rand.Next(30, 120));

                // יצירת המשלוח עם StartTime תקין
                DO.Delivery delivery = new DO.Delivery(
                    id: 0,
                    orderId: currentOrderId,
                    courierId: randomCourierId,
                    deliveryType: (DO.TransportType)rand.Next(0, 3),
                    deliveryStartTime: startTime,
                    actualDistance: Math.Round(rand.NextDouble() * 10, 3),
                    deliveryFinalState: null,
                    deliveryEndTime: null
                );

                // 20 הראשונות יהיו "סגורות" — מבטיחים ש-DeliveryEndTime != null וגדול מ-StartTime
                if (k < 20)
                {
                    DateTime endTime = startTime.AddMinutes(rand.Next(15, 45));
                    if (endTime <= startTime) endTime = startTime.AddMinutes(1); // safety
                    delivery = delivery with
                    {
                        DeliveryEndTime = endTime,
                        DeliveryFinalState = (DO.OrderStatus)new[] { DO.OrderStatus.Delivered, DO.OrderStatus.CustomerRefused, DO.OrderStatus.Cancelled }[rand.Next(3)]
                    };
                }
                // 10 הבאות יישארו "בטיפול" (EndTime = null)

                s_dal.Delivery.Create(delivery);
            }
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("שגיאת אתחול: נתונים קיימים.", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException($"שגיאת אתחול לא צפויה: {ex.Message}", ex);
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
            SecurityAndSalary.EnsureManagerInitialPassword(s_dal); // תוספת


            return new BO.Config
            {
                BossId = s_dal.Config.bossId,
               // BossPassword = s_dal.Config.bossPassword,
                BossPassword = "", // חלק מהתוספת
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

            if (!string.IsNullOrWhiteSpace(configuration.BossPassword))
            {
                // בדיקת חוזק + Hash
                var hashed = SecurityAndSalary.HashPassword(configuration.BossPassword);
                s_dal.Config.bossPassword = hashed;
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
