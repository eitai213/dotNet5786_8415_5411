using BL;
using BO;
using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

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
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running
    /// </summary>
    internal static readonly object BlMutex = new();
    /// <summary>
    /// The thread of the simulator
    /// </summary>
    private static volatile Thread? s_thread;
    /// <summary>
    /// The Interval for clock updating
    /// in minutes by second (default value is 1, will be set on Start())	
    /// </summary>
    private static int s_interval = 1;
    /// <summary>
    /// The flag that signs whether simulator is running
    /// </summary>
    private static volatile bool s_stop = false;

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BlInvalidActionException("Cannot perform the operation since Simulator is running");
    }



    private static void UpdateClock(DateTime newTime)
    {
        DateTime oldClock;

        // --- שלב 5 ד': נעילה סביב עדכון הנתונים ב-DAL ---
        lock (AdminManager.BlMutex)
        {
            oldClock = s_dal.Config.Clock;
            s_dal.Config.Clock = newTime;
        }

        // הפעלת עדכונים תקופתיים ב-ThreadPool (מחוץ ל-lock!)
        // המתודה PeriodicCouriersUpdates כבר מוגנת פנימית ב-AsyncMutex (לפי LAST_UPDATE)
        Task.Run(() => CourierManager.PeriodicCouriersUpdates(oldClock, newTime));

        // עדכון המשקיפים (תמיד מחוץ ל-lock כדי למנוע Deadlock)
        ClockUpdatedObservers?.Invoke();
        OrderManager.Observers.NotifyListUpdated();
    }


    private static void clockRunner()
    {
        while (!s_stop)
        {
            DateTime nextTime;

            // נעילה לצורך קריאת זמן נוכחי וחישוב הזמן הבא
            lock (AdminManager.BlMutex)
            {
                nextTime = s_dal.Config.Clock.AddMinutes(s_interval);
            }

            // עדכון השעון (המתודה UpdateClock כבר כוללת lock משלה)
            UpdateClock(nextTime);

            // הפעלת צעד סימולציה (מחוץ ל-lock)
            // המתודה ProcessSimulatorStepAsync מוגנת ב-AsyncMutex פנימי
            Task.Run(() => CourierManager.ProcessSimulatorStepAsync());

            try
            {
                Thread.Sleep(1000);
            }
            catch (ThreadInterruptedException) { }
        }
    }




    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                
    internal static void Start(int interval)
    {
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            s_thread = new(clockRunner) { Name = "ClockRunner" };
            s_thread.Start();
        }
    }


    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                
    internal static void Stop()
    {
        if (s_thread is not null)
        {
            s_stop = true;
            s_thread.Interrupt(); //awake a sleeping thread
            s_thread.Name = "ClockRunner stopped";
            s_thread = null;
        }
    }

    /// <summary>
    /// מאפס את בסיס הנתונים לקובצי XML ריקים ומחזיר את השעון להגדרות ברירת המחדל.
    /// </summary>
    internal static void ResetDB()
    {
        ThrowOnSimulatorIsRunning();

        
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


    internal static void InitializeDB()
    {
        // 1. הגנה מפני הרצה בזמן שהסימולטור פעיל
        ThrowOnSimulatorIsRunning();

      
            #region Mock Data Arrays
            string[] OrdererFullNames = { "Christopher Lee", "Amanda Harris", "Matthew Clark", "Ashley Lewis", "Jason Robinson", "Melissa Walker", "Kevin Young", "Stephanie Allen", "Brian King", "Nicole Wright", "Mark Scott", "Heather Green", "Paul Adams", "Tiffany Baker", "Steven Nelson", "Kimberly Carter", "Andrew Mitchell", "Amy Perez", "Ryan Roberts", "Angela Turner", "Daniel Hall", "Michelle White", "Anthony Thompson", "Laura Garcia", "Joshua Martinez", "Sarah Davis", "Jose Miller", "Karen Rodriguez", "Scott Hernandez", "Cynthia Lopez", "Eric Gonzalez", "Nancy Perez", "Stephen Sanchez", "Donna Ramirez", "Gregory Flores", "Brenda Gomez", "Justin Diaz", "Pamela Reyes", "Patrick Morales", "Sandra Jimenez", "Brandon Torres", "Debra Cruz", "Gary Ortiz", "Sharon Mendoza", "Samuel Castillo", "Ruth Vargas", "Edward Ruiz", "Maria Gutierrez", "Jeffrey Chavez", "Rebecca Alvarez" };
            string[] OrdererPhoneNumbers = { "0508215673", "0524491038", "0546752291", "0583198450", "0537720914", "0506338175", "0529940521", "0548126703", "0585562398", "0534017642", "0502189367", "0527395018", "0546112984", "0587843026", "0539651120", "0504783359", "0526027814", "0544590376", "0586241953", "0538805647", "0506097918", "0543444921", "0553934447", "0544886183", "0588103390", "0538614620", "0551831445", "0507156292", "0587128468", "0557680201", "0526620422", "0506020169", "0589996938", "0534491085", "0542695801", "0545851820", "0556153019", "0586639200", "0555023118", "0535940795", "0552107699", "0524555886", "0525588916", "0524387429", "0525163339", "0501446948", "0508209681", "0556248636", "0531166964", "0543050980" };
            string[] burgerDescriptions = { "Double cheese, extra bacon", "Just ketchup and pickles", "Everything on it, no onions", "Classic burger, plain and dry", "Lettuce, tomato, and mayo only", "Spicy with jalapeños and hot sauce", "BBQ sauce, bacon, and an onion ring", "Mushroom and Swiss, well done", "No cheese, add a fried egg", "Extra pickles, extra mayo", "Vegan patty, no cheese, all the veggies", "Just the patty and the bun", "Triple patty, extra cheese", "Blue cheese and caramelized onions", "No tomato, add extra lettuce", "Ketchup, mustard, and extra onions", "Guacamole and Swiss cheese", "Plain, just meat and cheese", "All sauces on the side", "No bun, lettuce wrap please", "Extra ketchup, no mustard", "Medium rare, American cheese", "Well done, cheddar, no pink", "Bacon, avocado, and ranch dressing", "Only mustard and relish", "No pickles, extra tomato", "Pesto and provolone cheese", "Onion rings inside, extra BBQ", "Spicy mayo and pepper jack cheese", "Just cheese, nothing else", "Double patty, no bun", "Lettuce, onion, pickle, no sauce", "Buffalo sauce and blue cheese dressing", "Pineapple and teriyaki sauce", "Just bacon, lots of it", "No meat, just the bun and veggies", "Tomatoes, onions, and lots of pepper", "Fries inside the burger", "Ranch and bacon, no vegetables", "Only lettuce and cheese", "Extra rare, just sear it", "Mayo and mustard mix", "Swiss cheese, hold the mushrooms", "Double onion, raw and grilled", "No sauces, just salt and pepper", "A1 sauce and crispy onions", "American cheese, ketchup only", "Gluten-free bun, no dairy", "All the veggies, extra hot peppers", "Garlic aioli and grilled onions" };
            string[] jerusalemAddresses = { "1 Jaffa Road, Jerusalem, Israel", "100 Jaffa Road, Jerusalem, Israel", "212 Jaffa Road, Jerusalem, Israel", "15 King George Street, Jerusalem, Israel", "30 King George Street, Jerusalem, Israel", "10 Ben Yehuda Street, Jerusalem, Israel", "25 Ben Yehuda Street, Jerusalem, Israel", "5 Agrippas Street, Jerusalem, Israel", "40 Agrippas Street, Jerusalem, Israel", "12 King David Street, Jerusalem, Israel", "26 King David Street, Jerusalem, Israel", "60 Derech Hebron, Jerusalem, Israel", "101 Derech Hebron, Jerusalem, Israel", "25 Emek Refaim Street, Jerusalem, Israel", "45 Emek Refaim Street, Jerusalem, Israel", "10 Nablus Road, Jerusalem, Israel", "4 Salah ad-Din Street, Jerusalem, Israel", "30 Hanevi'im Street, Jerusalem, Israel", "55 Hanevi'im Street, Jerusalem, Israel", "5 Bezalel Street, Jerusalem, Israel", "18 Bezalel Street, Jerusalem, Israel", "15 Ussishkin Street, Jerusalem, Israel", "22 Azza Street, Jerusalem, Israel", "42 Azza Street, Jerusalem, Israel", "10 Ramban Street, Jerusalem, Israel", "5 Keren Hayesod Street, Jerusalem, Israel", "20 Keren Hayesod Street, Jerusalem, Israel", "40 Shivtei Israel Street, Jerusalem, Israel", "100 Shmuel HaNavi Street, Jerusalem, Israel", "20 Bar Ilan Street, Jerusalem, Israel", "30 Derech Beit Lechem, Jerusalem, Israel", "12 HaPalmach Street, Jerusalem, Israel", "44 HaPalmach Street, Jerusalem, Israel", "25 Herzl Boulevard, Jerusalem, Israel", "100 Herzל Boulevard, Jerusalem, Israel", "160 Herzל Boulevard, Jerusalem, Israel", "10 Ruppin Road, Jerusalem, Israel", "1 Kaplan Street, Jerusalem, Israel", "50 Pierre Koenig Street, Jerusalem, Israel", "10 Yad Harutzim Street, Jerusalem, Israel" };
            #endregion

            Random rand = new Random();
            try
            {
                ResetDB();


            List<int> courierIds = new();


            /////הוספת השליח שמופיע בדוח פרויקט
            int Id = 111111111;
            courierIds.Add(Id);
            s_dal.Courier.Create(new DO.Courier(
                id: Id,
                name: "שימחה מוצים",
                phone: "0501234567",
                email: $"courier2133@gmail.com",
                password: SecurityAndSalary.HashPassword("Aa!!1234"),
                isActive: true,
                maxDistance: 50,
                startTime: DateTime.Now.AddMonths(-rand.Next(1, 12)),
                OrderTypeVehcile: DO.TransportType.Car));


            // --- 1. הוספת 20 שליחים ---
                for (int i = 0; i < 20; i++)
                {
                    int cId = 200000001 + i;
                    courierIds.Add(cId);
                    s_dal.Courier.Create(new DO.Courier(
                        id: cId,
                        name: OrdererFullNames[i],
                        phone: OrdererPhoneNumbers[i],
                        email: $"courier{i}@gmail.com",
                        password: SecurityAndSalary.HashPassword("Aa!!1234"),
                        isActive: true,
                        maxDistance: rand.Next(10, 50),
                        startTime: DateTime.Now.AddMonths(-rand.Next(1, 12)),
                        OrderTypeVehcile: (DO.TransportType)(i % 3)
                    ));
                }


                // --- 2. הוספת 50 הזמנות ---
        List<int> orderIds = new();
                for (int j = 0; j < 50; j++)
                {
                    s_dal.Order.Create(new DO.Order(
                        id: 0,
                        orderType: (DO.BurgerOrderType)rand.Next(1, 3),
                        orderVerbalDscription: burgerDescriptions[j % burgerDescriptions.Length],
                        address: jerusalemAddresses[j % jerusalemAddresses.Length],
                        latitude: 31.7 + rand.NextDouble() * 0.05,
                        longitude: 35.1 + rand.NextDouble() * 0.05,
                        ordererFullName: OrdererFullNames[j % OrdererFullNames.Length],
                        ordererPhoneNumber: OrdererPhoneNumbers[j % OrdererPhoneNumbers.Length],
                        orderTimeStart: s_dal.Config.Clock.AddMinutes(-rand.Next(30,80))
                    ));
                }
                // קריאת ה-IDs שנוצרו אוטומטית
                orderIds = s_dal.Order.ReadAll().Select(o => o.Id).ToList();

                // --- 3. יצירת 30 משלוחים (20 סגורים, 10 פעילים) ---
                HashSet<int> busyCouriers = new(); // מעקב אחרי שליחים שתפוסים בהזמנה פעילה

                for (int k = 0; k < 30; k++)
                {
                    if (k >= orderIds.Count) break;

                    int currentOrderId = orderIds[k];
                    bool isFinalState = (k < 20); // 20 הראשונים סגורים, 10 האחרונים בטיפול
                    int randomCourierId;

                    if (isFinalState)
                    {
                        // במשלוח סגור, השליח יכול להיות כל אחד כי הוא כבר סיים
                        randomCourierId = courierIds[rand.Next(courierIds.Count)];
                    }
                    else
                    {
                        // במשלוח פעיל, חייבים שליח שאינו ברשימת ה-busy
                        var available = courierIds.Where(id => !busyCouriers.Contains(id)).ToList();
                        if (!available.Any()) break; // הגנה למקרה שאין מספיק שליחים פנויים

                        randomCourierId = available[rand.Next(available.Count)];
                        busyCouriers.Add(randomCourierId); // סימון השליח כתפוס כרגע
                    }

                    DateTime startTime = s_dal.Config.Clock.AddMinutes(-rand.Next(30, 120));

                    DO.Delivery delivery = new DO.Delivery(
                        id: 0,
                        orderId: currentOrderId,
                        courierId: randomCourierId,
                        deliveryType: (DO.TransportType)rand.Next(0, 3),
                        deliveryStartTime: startTime,
                        actualDistance: Math.Round(rand.NextDouble() * 15, 2),
                        deliveryFinalState: null,
                        deliveryEndTime: null
                    );

                    if (isFinalState)
                    {
                        delivery = delivery with
                        {
                            DeliveryEndTime = startTime.AddMinutes(rand.Next(20, 50)),
                            DeliveryFinalState = (DO.OrderStatus)rand.Next(2, 5) // Delivered, Refused, Cancelled
                        };
                    }

                    s_dal.Delivery.Create(delivery);
                }
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException($"שגיאת אתחול: {ex.Message}", ex);
            }
        OrderManager.Observers.NotifyListUpdated();


    }

    internal static DateTime GetClock() => s_dal.Config.Clock;


    internal static void ForwardClock(TimeUnit unit)
    {
        // Simulator guard at the absolute start
        ThrowOnSimulatorIsRunning();

        try
        {
            DateTime oldClock;
            DateTime newTime;

            // Protect DAL access with the mutex
            
                oldClock = s_dal.Config.Clock;
                newTime = unit switch
                {
                    TimeUnit.MINUTE => oldClock.AddMinutes(1),
                    TimeUnit.HOUR => oldClock.AddHours(1),
                    TimeUnit.DAY => oldClock.AddDays(1),
                    TimeUnit.YEAR => oldClock.AddYears(1),
                    _ => oldClock
                };

                // update the DAL clock inside the lock
                s_dal.Config.Clock = newTime;
            

            // Run periodic updates outside the lock (Gold Rule)
            CourierManager.PeriodicCouriersUpdates(oldClock, newTime);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to update system clock", ex);
        }

        // Notify observers (outside locks)
        ConfigUpdatedObservers?.Invoke();
        OrderManager.Observers.NotifyListUpdated();
    }
    internal static BO.Config GetConfig()
    {
        try
        {
            // Ensure initial manager password exists / migrated.
            // If simulator runs, EnsureManagerInitialPassword will throw via ThrowOnSimulatorIsRunning().
            // In that case we skip migration now and return the config — migration can run later.
            try
            {
                SecurityAndSalary.EnsureManagerInitialPassword(s_dal); // may throw if simulator is running
            }
            catch (BO.BlInvalidActionException)
            {
                // Simulator is running — skip password migration for now.
            }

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
        // Simulator guard at the absolute start
        ThrowOnSimulatorIsRunning();

        bool configChanged = false; // stage 5

        // Protect all DAL reads/writes with the mutex
       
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
        

        if (configChanged)
            ConfigUpdatedObservers?.Invoke();
    }

    internal static void startSimulator(int interval)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        AdminManager.Start(interval); //stage 7
    }

    internal static void stopSimulator()
    {
        AdminManager.Stop(); //stage 7
    }
}
