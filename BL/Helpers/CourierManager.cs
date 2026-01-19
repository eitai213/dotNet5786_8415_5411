using BO;
using DalApi;
using Helpers;
namespace BL;

internal static class CourierManager
{

    // גישה לשכבת הנתונים
    private static readonly IDal s_dal = DalApi.Factory.Get;
    internal static ObserverManager Observers = new(); //stage 5

    // Mutex for simulator step processing stage 7
    private static readonly AsyncMutex s_simulatorStepMutex = new();
    private static readonly Random _rand = new Random();

    public static IEnumerable<CourierInList> GetCouriers(int requesterId, bool? isActiveFilter = null, CourierSortField? sortBy = null)
    {
        try
        {
            // Snapshot: read bossId and courier entities inside single lock and prevent deferred execution
            List<DO.Courier> courierEntities;
            int bossId;
            lock (AdminManager.BlMutex)
            {
                bossId = s_dal.Config.bossId;
                courierEntities = s_dal.Courier.ReadAll().ToList();
            }

            if (requesterId != bossId)
                throw new BlInvalidActionException("Only the manager can view courier list");

            // Create BO projection. Any further DAL access performed by helper methods will be responsible
            // for their own locking; we've satisfied the requirement to snapshot the list inside the lock.
            var couriers = courierEntities
                .Select(c => new CourierInList
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    MaxDistance = c.MaximumDistanceToDelivery,
                    TransportType = (TransportType)c.OrderType,
                    StartTime = c.StartTimeOfWork,
                    TotalLateOrders = CourierManager.TotalLateOrders(c.Id),
                    TotalOnTimeOrders = CourierManager.TotalOnTimeOrders(c.Id),
                    Salary = Helpers.SecurityAndSalary.CalculateCourierSalary(s_dal, c.Id),
                });

            if (isActiveFilter.HasValue)
                couriers = couriers.Where(c => c.IsActive == isActiveFilter.Value);

            return couriers;
        }
        catch (DO.DalXMLFileLoadCreateException ex)
        {
            throw new BlInvalidActionException("Failed to load courier list", ex);
        }
    }

    public static BO.Courier GetCourier(int requesterId, int courierId)
    {
        // א. שליפת נתוני השליח היבשים מה-DAL - snapshot courier + activeDelivery inside a single lock
        DO.Courier? c;
        DO.Delivery? activeDelivery;
        lock (AdminManager.BlMutex)
        {
            c = s_dal.Courier.Read(courierId);
            activeDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime == null).FirstOrDefault();
        }

        if (c == null)
            throw new BO.BlDoesNotExistException("Courier not found");

        // ב. בניית אובייקט ה-BO הבסיסי
        BO.Courier courierBO = new BO.Courier
        {
            Id = c.Id,
            Name = c.Name,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            //Password = c.Password,
            Password = "", // חלק מהתוספת של ההצפנה....
            IsActive = c.IsActive,
            MaxDistance = c.MaximumDistanceToDelivery,
            TransportType = (TransportType)c.OrderType,
            StartTime = c.StartTimeOfWork,
            Salary = SecurityAndSalary.CalculateCourierSalary(s_dal, courierId)//תוספת
        };

        courierBO.Salary = SecurityAndSalary.CalculateCourierSalary(s_dal, courierId); //תוספת


        // ג. כאן קורה ה"קסם": חישוב ההזמנה הנוכחית
        if (activeDelivery != null)
        {
            var fullOrder = OrderManager.GetOrder(requesterId, activeDelivery.OrderId);
            courierBO.CurrentOrder = new BO.OrderInProgress
            {
                DeliveryId = activeDelivery.Id,
                OrderId = activeDelivery.OrderId,
                ActualDistance = activeDelivery.ActualDistance,
                PickUpTime = activeDelivery.DeliveryStartTime, // זמן תחילת המשלוח

                // נתונים מתוך ישות ההזמנה המלאה (BO)
                BurgerOrderType = fullOrder.BurgerOrderType,
                Description = fullOrder.Description,
                DeliveryAddress = fullOrder.DeliveryAddress,
                AirDistance = fullOrder.AirDistance,
                CustomerName = fullOrder.CustomerName,
                CustomerPhone = fullOrder.CustomerPhone,
                OrderCreationTime = fullOrder.OrderCreationTime,
                ExpectedSupplyTime = fullOrder.ExpectedSupplyTime,
                MaxSupplyTime = fullOrder.MaxSupplyTime,
                Status = fullOrder.CurrentStatus,
                ScheduleStatus = fullOrder.ScheduleStatus,
                TimeRemaining = fullOrder.TimeRemaining

            };
            // אם נמצא משלוח פעיל, אנחנו הופכים את ה-OrderId לאובייקט הזמנה מלא (BO.Order)
            // ומציבים אותו בתוך ה-CurrentOrder
        }
        else
        {
            // אם לא נמצא משלוח פעיל, המאפיין נשאר null
            courierBO.CurrentOrder = null;
        }

        return courierBO;
    }
    public static void UpdateCourier(int requesterId, Courier courier)
    {
        // Simulator guard at absolute start
        AdminManager.ThrowOnSimulatorIsRunning();

        try
        {
            DO.Courier existing;
            // read existing courier under lock
            lock (AdminManager.BlMutex)
            {
                existing = s_dal.Courier.Read(courier.Id) ?? throw new BlDoesNotExistException("Courier not found");
            }

            // prepare password outside lock
            string passwordToStore = Helpers.SecurityAndSalary.PrepareCourierPasswordForStorage(courier.Password, existing.Password);

            // read bossId under lock for permission check
            int bossId;
            lock (AdminManager.BlMutex)
            {
                bossId = s_dal.Config.bossId;
            }

            if (requesterId != bossId && requesterId != courier.Id)
                throw new BlInvalidActionException("Only the manager Or This Courier can update This Courier");

            // update DAL under lock
            lock (AdminManager.BlMutex)
            {
                s_dal.Courier.Update(new DO.Courier(
                    courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                    passwordToStore, courier.IsActive, courier.MaxDistance,
                    courier.StartTime, (DO.TransportType)courier.TransportType
                ));
            }

            // ✅ חשוב: לעדכן גם פריט וגם רשימה
            Observers.NotifyItemUpdated(courier.Id);
            Observers.NotifyListUpdated();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Courier not found for update", ex);
        }
    }


    public static void AddCourier(int requesterId, Courier courier)
    {
        // Simulator guard at absolute start
        AdminManager.ThrowOnSimulatorIsRunning();

        try
        {
            // read bossId under lock
            int bossId;
            lock (AdminManager.BlMutex)
            {
                bossId = s_dal.Config.bossId;
            }

            if (requesterId != bossId)
                throw new BlInvalidActionException("Only the manager can add a courier");

            if (string.IsNullOrWhiteSpace(courier.Password))
                throw new BlInvalidActionException("Initial courier password is required.");

            string hashed = Helpers.SecurityAndSalary.HashPassword(courier.Password);

            // create under lock
            lock (AdminManager.BlMutex)
            {
                s_dal.Courier.Create(new DO.Courier(
                    courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                    hashed, courier.IsActive, courier.MaxDistance,
                    courier.StartTime, (DO.TransportType)courier.TransportType
                ));
            }
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Courier already exists", ex);
        }

        Observers.NotifyListUpdated(); // stage 5
    }

    public static void DeleteCourier(int requesterId, int courierId)
    {
        // Simulator guard at absolute start
        AdminManager.ThrowOnSimulatorIsRunning();

        try
        {
            // read bossId under lock
            int bossId;
            lock (AdminManager.BlMutex)
            {
                bossId = s_dal.Config.bossId;
            }

            if (requesterId != bossId)
                throw new BlInvalidActionException("Only the manager can delete couriers");

            // delete under lock
            lock (AdminManager.BlMutex)
            {
                s_dal.Courier.Delete(courierId);
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Courier not found", ex);
        }

        Observers.NotifyListUpdated(); // stage 5
    }






    /// <summary>
    /// מתודה לצורך עדכון מצב תקופתי לשליחים  
    /// מופעלת לאחר כל עדכון של שעון המערכת.
    /// מסננת ומעדכנת שליחים שעברה שנה מאז תחילת עבודתם.
    /// </summary>
    // 1. הגדרת ה-Mutex כפי שהתבקשת
    private static readonly AsyncMutex s_periodicMutex = new();

    internal static void PeriodicCouriersUpdates(DateTime oldClock, DateTime newClock)
    {
        // חוק LAST_UPDATE: בדיקה ראשונית אם בכלל צריך לעבוד (חוסך משאבים)
        if (oldClock.Date == newClock.Date)
            return;

        if (s_periodicMutex.CheckAndSetInProgress())
            return;

        try
        {
            List<DO.Courier> toUpdate;
            List<int> updatedIds = new();

            lock (AdminManager.BlMutex)
            {
                toUpdate = s_dal.Courier.ReadAll(c => c.IsActive)
                             .Where(c => (newClock - c.StartTimeOfWork).TotalDays >= 365)
                             .ToList(); // Snapshot
            }

            foreach (var c in toUpdate)
            {
                try
                {
                    lock (AdminManager.BlMutex)
                    {
                        s_dal.Courier.Update(c with { IsActive = false });
                    }
                    updatedIds.Add(c.Id); // ריכוז מזהים לפי פרק 5ז
                }
                catch { }
            }

            // Notifications מחוץ לכל לולאות העדכון והנעילות
            foreach (var id in updatedIds)
            {
                Observers.NotifyItemUpdated(id);
            }
            if (updatedIds.Any()) Observers.NotifyListUpdated();
        }
        finally
        {
            s_periodicMutex.UnsetInProgress();
        }
    }

    /// <summary>
    /// Authenticates a user based on their ID and optional password, and determines their role.
    /// </summary>
    /// <param name="id">The unique identifier of the user to authenticate.</param>
    /// <param name="password">The password associated with the user. This parameter is optional and may be null.</param>
    /// <returns>A string representing the role of the authenticated user. Returns <see langword="Manager"/> if the user is the
    /// system manager, or <see langword="Courier"/> if the user is a courier.</returns>
    /// <exception cref="BlDoesNotExistException">Thrown if no courier exists with the specified <paramref name="id"/>.</exception>
    /// <exception cref="BlInvalidActionException">Thrown if the provided <paramref name="password"/> is incorrect for the specified courier, or if there is an
    /// issue accessing courier data.</exception>
    internal static string Login(int id, string? password = null)
    {
        try
        {
            // Ensure manager initial password - this uses DAL, so perform under lock
            lock (AdminManager.BlMutex)
            {
                Helpers.SecurityAndSalary.EnsureManagerInitialPassword(s_dal);
            }

            // Snapshot config/boss values and courier entity access under lock where needed
            lock (AdminManager.BlMutex)
            {
                if (id == s_dal.Config.bossId && Helpers.SecurityAndSalary.VerifyPassword(password, s_dal.Config.bossPassword))
                {
                    // אם במקרה נשמר plain ישן – אפשר למגר ל-hash (כבר כמעט לא יהיה)
                    if (!Helpers.SecurityAndSalary.IsHashed(s_dal.Config.bossPassword) && !string.IsNullOrEmpty(password))
                    {
                        s_dal.Config.bossPassword = Helpers.SecurityAndSalary.HashPassword(password);
                    }

                    return "Manager";
                }
            }

            DO.Courier? courier;
            lock (AdminManager.BlMutex)
            {
                courier = s_dal.Courier.Read(id);
            }

            if (courier == null)
                throw new BlDoesNotExistException("Wrong User ID"); // תוספת

            if (!Helpers.SecurityAndSalary.VerifyPassword(password, courier.Password))
                throw new BlInvalidActionException("Wrong password");

            // מיגרציה אם נשמר Plain: update must be inside lock
            if (!Helpers.SecurityAndSalary.IsHashed(courier.Password) && !string.IsNullOrEmpty(password))
            {
                var migrated = Helpers.SecurityAndSalary.HashPassword(password);
                lock (AdminManager.BlMutex)
                {
                    s_dal.Courier.Update(courier with { Password = migrated });
                }
            }

            return "Courier";
        }
        catch (DO.DalXMLFileLoadCreateException ex)
        {
            throw new BlInvalidActionException("Failed to access courier data", ex);
        }
    }
    /// <summary>
    /// מחשב את סך ההזמנות שסופקו באיחור על ידי שליח מסוים.
    /// </summary>
    /// <param name="courierId">ת"ז של השליח</param>
    /// <returns>מספר ההזמנות המאחרות</returns>
    internal static int TotalLateOrders(int courierId)
    {
        // Snapshot deliveries inside lock to avoid deferred execution and ensure consistency.
        List<DO.Delivery> deliveries;
        lock (AdminManager.BlMutex)
        {
            deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).ToList();
        }

        int lateCount = 0;

        foreach (var d in deliveries)
        {
            // If delivery not finished, skip
            if (d.DeliveryEndTime == null) continue;

            // Read associated order and config under lock
            DO.Order? order;
            DateTime maxSupplyTime;
            lock (AdminManager.BlMutex)
            {
                order = s_dal.Order.Read(d.OrderId);
                if (order == null) continue;
                maxSupplyTime = order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange;
            }

            if (d.DeliveryEndTime > maxSupplyTime) lateCount++;
        }

        return lateCount;
    }
    /// <summary>
    /// Returns the number of orders delivered on-time by the given courier.
    /// An on-time delivery is a delivery that has a non-null end time
    /// and that end time is less than or equal to the order's max supply time
    /// (order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange).
    /// </summary>
    /// <param name="courierId">Courier national id</param>
    /// <returns>Count of on-time deliveries</returns>
    internal static int TotalOnTimeOrders(int courierId)
    {
        try
        {
            // Snapshot deliveries inside lock
            List<DO.Delivery> deliveries;
            lock (AdminManager.BlMutex)
            {
                deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).ToList();
            }

            int onTimeCount = 0;

            foreach (var d in deliveries)
            {
                // delivery must be finished
                if (d.DeliveryEndTime == null) continue;

                // load matching order and config under lock
                DO.Order? order;
                DateTime maxSupplyTime;
                lock (AdminManager.BlMutex)
                {
                    order = s_dal.Order.Read(d.OrderId);
                    if (order == null) continue;
                    maxSupplyTime = order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange;
                }

                if (d.DeliveryEndTime <= maxSupplyTime) onTimeCount++;
            }

            return onTimeCount;
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to calculate on-time orders", ex);
        }
    }



    internal static IEnumerable<CourierInList> SortCouriers(
    IEnumerable<CourierInList> couriers,
    CourierSortField sortField,
    bool descending = false)
    {
        if (couriers == null) throw new ArgumentNullException(nameof(couriers));

        if (sortField == CourierSortField.All)
            return couriers;

        Func<CourierInList, object> keySelector = sortField switch
        {
            CourierSortField.byID => c => c.Id,
            CourierSortField.byName => c => c.Name ?? string.Empty,
            CourierSortField.byDistanceFromTheResturant => c => c.MaxDistance,
            _ => c => c.Id
        };

        // מיון + Tie-breaker יציב לפי Id
        return descending
            ? couriers.OrderByDescending(keySelector).ThenBy(c => c.Id)
            : couriers.OrderBy(keySelector).ThenBy(c => c.Id);
    }





    internal static void ChangePassword(int courierId, string oldPassword, string newPassword)//תוספת
    {
        // Simulator guard at absolute start
        AdminManager.ThrowOnSimulatorIsRunning();

        DO.Courier courier;
        // read under lock
        lock (AdminManager.BlMutex)
        {
            courier = s_dal.Courier.Read(courierId) ?? throw new BlDoesNotExistException("Courier not found");
        }

        if (!Helpers.SecurityAndSalary.VerifyPassword(oldPassword, courier.Password))
            throw new BlInvalidActionException("Old password is incorrect");

        // בדיקת חוזק + Hash (no DAL)
        var hashed = Helpers.SecurityAndSalary.HashPassword(newPassword);

        // update under lock
        lock (AdminManager.BlMutex)
        {
            s_dal.Courier.Update(courier with { Password = hashed });
        }

        Observers.NotifyItemUpdated(courierId);
    }

    /// <summary>
    /// לוגיקת הסימולציה עבור צעד בודד (דקה) - מבוצע עבור כל השליחים
    /// </summary>

    private static readonly AsyncMutex s_simulatorMutex = new();

    internal static async Task ProcessSimulatorStepAsync()
    {
        if (s_simulatorMutex.CheckAndSetInProgress())
            return;

        try
        {
            List<DO.Courier> couriers;
            List<DO.Order> openOrders;
            List<int> updatedCourierIds = new();
            List<int> updatedOrderIds = new();

            // 1. שליפת נתונים מרוכזת תחת נעילה אחת למניעת התנגשויות XML
            lock (AdminManager.BlMutex)
            {
                couriers = s_dal.Courier.ReadAll(c => c.IsActive).ToList();
                // שליפת הזמנות בסטטוס OPEN בלבד
                openOrders = s_dal.Order.ReadAll(o => OrderManager.GetOrderStatus(o.Id) == BO.OrderStatus.Open).ToList();
            }

            foreach (var courier in couriers)
            {
                DO.Delivery? activeDelivery;
                lock (AdminManager.BlMutex)
                {
                    activeDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courier.Id && d.DeliveryEndTime == null).FirstOrDefault();
                }

                if (activeDelivery == null)
                {
                    // ניסיון שיוך הזמנה חדשה
                    // הגדלתי זמנית את ההסתברות ל-25% כדי שתראה תוצאות מהר יותר
                    if (_rand.NextDouble() < 0.25 && openOrders.Any())
                    {
                        var randomOrder = openOrders[_rand.Next(openOrders.Count)];

                        try
                        {
                            // ניסיון שיוך - המתודה הזו בודקת מרחק וולידציות
                            await OrderManager.AssignOrderToCourierAsync(0, courier.Id, randomOrder.Id,false);

                            System.Diagnostics.Debug.WriteLine($"[Simulator] SUCCESS: Assigned Order {randomOrder.Id} to Courier {courier.Id}");
                            openOrders.Remove(randomOrder);

                            // עדכון רשימת המזהים לרענון ה-UI בסוף
                            updatedOrderIds.Add(randomOrder.Id);
                            updatedCourierIds.Add(courier.Id);
                        }
                        catch (Exception ex)
                        {
                            // כאן תקבל את התשובה למה זה לא נאסף (למשל: "Order is too far")
                            System.Diagnostics.Debug.WriteLine($"[Simulator] ASSIGN FAILED for Order {randomOrder.Id}: {ex.Message}");
                        }
                    }
                }
                else
                {
                    // לוגיקת סיום משלוח
                    var currentTime = AdminManager.GetClock();
                    // זמן נסיעה רנדומלי בין 10 ל-30 דקות
                    if ((currentTime - activeDelivery.DeliveryStartTime).TotalMinutes >= _rand.Next(10, 31))
                    {
                        lock (AdminManager.BlMutex)
                        {
                            s_dal.Delivery.Update(activeDelivery with
                            {
                                DeliveryFinalState = DO.OrderStatus.Delivered,
                                DeliveryEndTime = currentTime
                            });
                        }
                        System.Diagnostics.Debug.WriteLine($"[Simulator] COMPLETED: Courier {courier.Id} delivered Order {activeDelivery.OrderId}");
                        updatedOrderIds.Add(activeDelivery.OrderId);
                        updatedCourierIds.Add(courier.Id);
                    }
                    // הסתברות קטנה לביטול/חזרת משלוח (10%)
                    else if (_rand.NextDouble() < 0.03)
                    {
                        SimulatorAbortDelivery(activeDelivery);
                    }
                }
            }

            // 2. שליחת התראות למשקיפים (Observers) בסיום הצעד
            // עושים זאת מחוץ ללולאות ובצורה מרוכזת
            foreach (var id in updatedOrderIds.Distinct()) OrderManager.Observers.NotifyItemUpdated(id);
            foreach (var id in updatedCourierIds.Distinct()) Observers.NotifyItemUpdated(id);

            if (updatedOrderIds.Any() || updatedCourierIds.Any())
            {
                Observers.NotifyListUpdated();
                OrderManager.Observers.NotifyListUpdated();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Simulator] CRITICAL ERROR in Step: {ex.Message}");
        }
        finally
        {
            s_simulatorMutex.UnsetInProgress();
        }
    }
    /// <summary>
    /// מתודת עזר לסימולטור לביטול משלוח קיים (Abort)
    /// </summary>
    private static void SimulatorAbortDelivery(DO.Delivery del)
    {
        lock (AdminManager.BlMutex)
        {
            del.DeliveryFinalState = DO.OrderStatus.Cancelled;
            del.DeliveryEndTime = AdminManager.GetClock();
            s_dal.Delivery.Update(del);
        }
        OrderManager.Observers.NotifyItemUpdated(del.OrderId);
        Observers.NotifyItemUpdated(del.CourierId);
    }

}