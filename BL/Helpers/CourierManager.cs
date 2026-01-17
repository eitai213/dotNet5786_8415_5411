using BO;
using DalApi;
using Helpers;
namespace BL;

internal static class CourierManager
{

    // גישה לשכבת הנתונים
    private static readonly IDal s_dal = DalApi.Factory.Get;
    internal static ObserverManager Observers = new(); //stage 5

    public static IEnumerable<CourierInList> GetCouriers(int requesterId, bool? isActiveFilter = null, CourierSortField? sortBy = null)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can view courier list");

            var couriers = s_dal.Courier.ReadAll()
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
        // א. שליפת נתוני השליח היבשים מה-DAL
        var c = s_dal.Courier.Read(courierId)
            ?? throw new BO.BlDoesNotExistException("Courier not found");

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
        // אנחנו מחפשים ב-DAL משלוח של השליח הזה שעדיין לא הסתיים (EndTime הוא null)
        var activeDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime == null)
                                           .FirstOrDefault();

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
        try
        {

            var existing = s_dal.Courier.Read(courier.Id) ?? throw new BlDoesNotExistException("Courier not found");
            string passwordToStore = Helpers.SecurityAndSalary.PrepareCourierPasswordForStorage(courier.Password, existing.Password);



            if (requesterId != s_dal.Config.bossId && requesterId != courier.Id)
                throw new BlInvalidActionException("Only the manager Or This Courier can update This Courier");

            s_dal.Courier.Update(new DO.Courier(
                courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                passwordToStore, courier.IsActive, courier.MaxDistance,
                courier.StartTime, (DO.TransportType)courier.TransportType
            ));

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
        try
        {

            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can add a courier");

            if (string.IsNullOrWhiteSpace(courier.Password))
                throw new BlInvalidActionException("Initial courier password is required.");

            string hashed = Helpers.SecurityAndSalary.HashPassword(courier.Password);


            s_dal.Courier.Create(new DO.Courier(
                courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                hashed, courier.IsActive, courier.MaxDistance,
                courier.StartTime, (DO.TransportType)courier.TransportType
            ));
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Courier already exists", ex);
        }
        Observers.NotifyListUpdated(); // stage 5
    }

    public static void DeleteCourier(int requesterId, int courierId)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can delete couriers");

            s_dal.Courier.Delete(courierId);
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
    internal static void PeriodicCouriersUpdates(DateTime oldClock, DateTime newClock)
    {
        s_dal.Courier.ReadAll(c => c.IsActive) // 1. שליפת כל הפעילים
             .Where(c => (newClock - c.StartTimeOfWork).TotalDays >= 365) // 2. סינון: רק מי שעברה שנה
             .ToList() // 3. המרה לרשימה כדי לאפשר ביצוע פעולה (ForEach)
             .ForEach(c => // 4. ביצוע העדכון על כל איבר ברשימה המסוננת
             {
                 try
                 {
                     s_dal.Courier.Update(c with { IsActive = false });
                 }
                 catch (Exception)
                 {

                 }
             });
        Observers.NotifyListUpdated(); // stage 5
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
            Helpers.SecurityAndSalary.EnsureManagerInitialPassword(s_dal);//תוספת

            if (id == s_dal.Config.bossId && Helpers.SecurityAndSalary.VerifyPassword(password, s_dal.Config.bossPassword))
            {
                // אם במקרה נשמר plain ישן – אפשר למגר ל-hash (כבר כמעט לא יהיה)
                if (!Helpers.SecurityAndSalary.IsHashed(s_dal.Config.bossPassword) && !string.IsNullOrEmpty(password))
                    s_dal.Config.bossPassword = Helpers.SecurityAndSalary.HashPassword(password);

                return "Manager";
            }


            var courier = s_dal.Courier.Read(id);
            if (courier == null)
                throw new BlDoesNotExistException("Wrong User ID"); // תוספת

            if (!Helpers.SecurityAndSalary.VerifyPassword(password, courier.Password))
                throw new BlInvalidActionException("Wrong password");

            // מיגרציה אם נשמר Plain:
            if (!Helpers.SecurityAndSalary.IsHashed(courier.Password) && !string.IsNullOrEmpty(password))
            {
                var migrated = Helpers.SecurityAndSalary.HashPassword(password);
                s_dal.Courier.Update(courier with { Password = migrated });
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
        // 1. שליפת כל המשלוחים שבוצעו על ידי השליח הזה
        var deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId);

        // 2. סינון וספירה: כמה מהם הם גם "סגורים" (יש זמן סיום) וגם "באיחור"
        int lateCount = deliveries.Count(d =>
        {
            // אם המשלוח עדיין לא הסתיים, הוא לא נספר כ"סופק באיחור" לצורך היסטוריה
            if (d.DeliveryEndTime == null) return false;

            // שליפת ההזמנה המתאימה כדי לדעת מה היה הדד-ליין שלה
            // (הנחה: זמן האספקה המירבי מחושב לפי זמן יצירת ההזמנה + טווח אספקה מהקונפיגורציה)
            var order = s_dal.Order.Read(d.OrderId);
            if (order == null) return false; // מקרה קצה חריג

            // חישוב זמן האספקה המירבי (MaxSupplyTime)
            DateTime maxSupplyTime = order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange;

            // בדיקה האם זמן הסיום בפועל היה אחרי הזמן המירבי
            return d.DeliveryEndTime > maxSupplyTime;
        });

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
            var deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId);

            int onTimeCount = deliveries.Count(d =>
            {
                // delivery must be finished
                if (d.DeliveryEndTime == null) return false;

                // load matching order
                var order = s_dal.Order.Read(d.OrderId);
                if (order == null) return false;

                // compute deadline using DAL config (note spelling MaxTimeSupllyRange)
                DateTime maxSupplyTime = order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange;

                return d.DeliveryEndTime <= maxSupplyTime;
            });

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
        var courier = s_dal.Courier.Read(courierId) ?? throw new BlDoesNotExistException("Courier not found");

        if (!Helpers.SecurityAndSalary.VerifyPassword(oldPassword, courier.Password))
            throw new BlInvalidActionException("Old password is incorrect");

        // בדיקת חוזק + Hash
        var hashed = Helpers.SecurityAndSalary.HashPassword(newPassword);

        s_dal.Courier.Update(courier with { Password = hashed });

        Observers.NotifyItemUpdated(courierId);
    }

}