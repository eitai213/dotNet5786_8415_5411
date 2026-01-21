using BL;
using BO;
using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Diagnostics;
using System.Threading;
using System.Text.Json;
using System.Threading.Tasks;

namespace Helpers
{
    internal static class OrderManager
    {
        private static IDal s_dal = Factory.Get; //stage 4
        internal static ObserverManager Observers = new(); //stage 5


        internal static int[] GetOrderStatistics(int requesterId)
        {
            try
            {
                int openCount;
                lock (AdminManager.BlMutex) // הגנה על הקריאה מה-DAL
                {
                    if (requesterId != s_dal.Config.bossId)
                        throw new BlInvalidActionException("Only the manager can view statistics");

                    openCount = s_dal.Order.ReadAll().Count();
                }
                return new int[] { openCount };
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to calculate order statistics", ex);
            }
        }

        internal static IEnumerable<OrderInList> GetOrders(int requesterId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {
                List<DO.Order> orders;
                int bossId;

                // שלב 5 ז': שליפת Snapshot מלאה תחת נעילה
                lock (AdminManager.BlMutex)
                {
                    bossId = s_dal.Config.bossId;
                    orders = s_dal.Order.ReadAll().ToList(); // ToList חובה כאן!
                }

                if (requesterId != bossId)
                    throw new BlInvalidActionException("Only the manager can view orders");

                // שלב ב': המרה ל-BO מחוץ לנעילה (הנתונים כבר בזיכרון)
                return orders.Select(o => new OrderInList
                {
                    CustomerName = o.OrdererFullName,
                    DeliveryId = OrderManager.GetDeliveryId(o.Id), // מתודה זו כבר כוללת lock פנימי
                    OrderId = o.Id,
                    BurgerOrderType = (BurgerOrderType)o.OrderType,
                    AirDistance = OrderManager.GetAirDistance(o), // מתודה זו כבר כוללת lock פנימי
                    Status = OrderManager.GetOrderStatus(o.Id),
                    ScheduleStatus = OrderManager.GetScheduleStatus(o),
                    TimeRemaining = OrderManager.GetTimeRemaining(o, null),
                    ProcessingTime = OrderManager.GetProcessingTime(o.Id),
                    AmountOfDeliveries = OrderManager.GetAmountOfDeliveries(o.Id)
                }).ToList(); // הפיכה לרשימה סופית לפני החזרה ל-UI
            }
            catch (Exception ex) { throw new BlInvalidActionException("Failed to load order list", ex); }
        }

        internal static Order GetOrder(int requesterId, int orderId)
        {
            DO.Order? o;
            List<DO.Delivery> deliveries;

            lock (AdminManager.BlMutex)
            {
                o = s_dal.Order.Read(orderId);
                if (o == null) throw new BlDoesNotExistException("Order not found");

                deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
            }

            // בניית האובייקט - שים לב שנעטוף את השם של השליח ב-lock קטן בתוך הלולאה
            return new Order
            {
                Id = o.Id,
                BurgerOrderType = (BurgerOrderType)o.OrderType,
                Description = o.OrderVerbalDscription,
                DeliveryAddress = o.address,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                CustomerName = o.OrdererFullName,
                CustomerPhone = o.OrdererPhoneNumber,
                OrderCreationTime = o.OrderTimeStart,
                CurrentStatus = OrderManager.GetOrderStatus(o.Id),
                ScheduleStatus = OrderManager.GetScheduleStatus(o),
                Deliveries = deliveries.Select(d => {
                    string courierName;
                    lock (AdminManager.BlMutex) { courierName = s_dal.Courier.Read(d.CourierId)?.Name ?? "Unknown"; }
                    return new DeliveryPerOrderInList
                    {
                        DeliveryId = d.Id,
                        CourierId = d.CourierId,
                        CourierName = courierName,
                        TransportType = (TransportType)(d.DeliveryType ?? 0),
                        StartTime = d.DeliveryStartTime,
                        EndTime = d.DeliveryEndTime,
                        Status = d.DeliveryFinalState != null ? (OrderStatus)d.DeliveryFinalState : null,
                        ProcessingTime = d.DeliveryEndTime - d.DeliveryStartTime
                    };
                }).ToList()
            };
        }

        internal static async Task UpdateOrder(int requesterId, Order order)
        {
            // Simulator guard at absolute start
            AdminManager.ThrowOnSimulatorIsRunning();

            try
            {
                // protect DAL reads/writes with mutex
                lock (AdminManager.BlMutex)
                {
                    var existing = s_dal.Order.Read(order.Id);
                    if (existing == null)
                        throw new BlDoesNotExistException("Order not found for update");

                    // only open orders can be updated
                    if (order.CurrentStatus != OrderStatus.Open)
                        throw new BlInvalidActionException("Only open orders can be updated");

                    s_dal.Order.Update(new DO.Order(order.Id,
                        (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                        order.DeliveryAddress, order.Latitude, order.Longitude,
                        order.CustomerName, order.CustomerPhone, order.OrderCreationTime));
                }
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }

            Observers.NotifyItemUpdated(order.Id);
            await Task.CompletedTask.ConfigureAwait(false);
        }

        internal static async Task AddOrder(int requesterId, Order order)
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
                    throw new BlInvalidActionException("Only the manager can add an order");

                s_dal.Order.Create(new DO.Order(0,
                    (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                    order.DeliveryAddress, order.Latitude, order.Longitude,
                    order.CustomerName, order.CustomerPhone, AdminManager.GetClock()));

                // Find the new order Id (Create doesn't return id in your DAL)
                int newId = s_dal.Order.ReadAll().Max(o => o.Id);
                var created = s_dal.Order.Read(newId);
                if (created != null)
                {
                    EmailService.NotifyNewOrderToNearbyCouriers(s_dal, created); /// תוספת

                }
            }
            catch (DO.DalAlreadyExistException ex)
            {
                throw new BlAlreadyExistsException("Order already exists", ex);
            }

            Observers.NotifyListUpdated();
            await Task.CompletedTask.ConfigureAwait(false);
        }


        /// <summary>
        /// לא מוחק את ההזמנה אלא רק משנה את הססטוס שלה ל - cancellOrder
        /// </summary>
        internal static void CancelOrder(int requesterId, int orderId)
        {
            // Simulator guard at absolute start
            AdminManager.ThrowOnSimulatorIsRunning();

            try
            {
                // הרשאות: רק מנהל
                if (requesterId != s_dal.Config.bossId)
                    throw new BlInvalidActionException("Only the manager can cancel orders");

                var order = s_dal.Order.Read(orderId);
                if (order == null)
                    throw new BlDoesNotExistException("Order not found");

                var status = GetOrderStatus(orderId);

                if (status == OrderStatus.Delivered)
                    throw new BlInvalidActionException("can't cancel Order that already deliverd");
                if (status == OrderStatus.CustomerRefused)
                    throw new BlInvalidActionException("can't cancel Order that customer refused");
                if (status == OrderStatus.Cancelled)
                    throw new BlInvalidActionException("Order already canceled");

                var now = AdminManager.GetClock();

                // אם ההזמנה בטיפול - חייב להיות משלוח פעיל (DeliveryEndTime == null)
                if (status == OrderStatus.InProgress)
                {
                    var activeDelivery = s_dal.Delivery
                        .ReadAll(d => d.OrderId == orderId && d.DeliveryEndTime == null)
                        .FirstOrDefault();

                    if (activeDelivery == null)
                        throw new BlInvalidActionException("Order is InProgress but active delivery not found");

                    // סוגרים את המשלוח כ- Cancelled
                    activeDelivery.DeliveryFinalState = DO.OrderStatus.Cancelled;
                    activeDelivery.DeliveryEndTime = now;
                    s_dal.Delivery.Update(activeDelivery);

                    // מייל לשליח על ביטול הזמנה באמצע משלוח
                    EmailService.NotifyCourierOrderCancelled(s_dal, activeDelivery.CourierId, order);

                    // עדכון UI גם אצל שליח (כי המשלוח שלו נסגר)
                    BL.CourierManager.Observers.NotifyItemUpdated(activeDelivery.CourierId);
                    Observers.NotifyItemUpdated(activeDelivery.CourierId);
                }
                else
                {
                    // ההזמנה פתוחה (Open) - ייתכן שאין Deliveries בכלל
                    // כדי שהסטטוס יחושב כ-Cancelled, ניצור Delivery "סוגר"
                    s_dal.Delivery.Create(new DO.Delivery(
                        id: 0,
                        orderId: orderId,
                        courierId: 0,
                        deliveryType: null,
                        deliveryStartTime: now,
                        actualDistance: null,
                        deliveryFinalState: DO.OrderStatus.Cancelled,
                        deliveryEndTime: now
                    ));
                }

                // עדכון UI להזמנה
                Observers.NotifyItemUpdated(orderId);
                Observers.NotifyListUpdated();
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }
        }



        internal static void AssignOrderToCourier(int requesterId, int courierId, int orderId)
        {
            try
            {
                // 1. בדיקת קיום ישויות ב-DAL
                var doOrder = s_dal.Order.Read(orderId)
                    ?? throw new BlDoesNotExistException($"Order {orderId} not found");
                var doCourier = s_dal.Courier.Read(courierId)
                    ?? throw new BlDoesNotExistException($"Courier {courierId} not found");

                // 3. בדיקת סטטוס השליח
                if (!doCourier.IsActive)
                    throw new BlInvalidActionException("Cannot assign order to an inactive courier");

                // 4. בדיקת זמינות השליח - האם יש לו כבר משלוח פעיל?
                bool hasActiveDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime == null).Any();
                if (hasActiveDelivery)
                    throw new BlInvalidActionException("Courier already has an active delivery in progress");

                // 5. בדיקת סטטוס ההזמנה - האם היא פתוחה?
                if (OrderManager.GetOrderStatus(orderId) != BO.OrderStatus.Open)
                    throw new BlInvalidActionException("Order is not available for pickup (Status is not Open)");

                // 6. בדיקת מרחק (דרישת חובה ב-BL)
                double? distance = OrderManager.CalculateActualDistance(doOrder, (BO.TransportType)doCourier.OrderType);
                if (distance > doCourier.MaximumDistanceToDelivery)
                    throw new BlInvalidActionException($"Order is too far {distance - (doCourier.MaximumDistanceToDelivery)}  km for this courier's limit");

                // --- שלב הביצוע ב-DAL ---

                // 7. עדכון סטטוס ההזמנה ל-InProgress ושמירה ב-DAL

                // 8. יצירת רשומת משלוח (Delivery) חדשה ב-DAL
                s_dal.Delivery.Create(new DO.Delivery(
                    id: 0, // מספר רץ ייווצר ב-DAL
                    orderId: orderId,
                    courierId: courierId,
                    deliveryType: doCourier.OrderType, //
                    deliveryStartTime: AdminManager.GetClock(),
                    actualDistance: distance, // בשלב האיסוף מחשבים מרחק אווירי/משוער
                    deliveryFinalState: null,
                    deliveryEndTime: null
                ));

                // 9. הודעה למשקיפים לעדכון ה-UI בזמן אמת
                // Notify courier observers about courier change
                BL.CourierManager.Observers.NotifyItemUpdated(courierId);

                // Notify order observers about order change
                Observers.NotifyItemUpdated(orderId);

                // Trace who will be notified
                Debug.WriteLine($"[OrderManager] AssignOrderToCourier: notifying. OrderManager.Observers hash={Observers.GetHashCode()}, CourierManager.Observers hash={BL.CourierManager.Observers.GetHashCode()} (Thread {Thread.CurrentThread.ManagedThreadId})");

                // Update lists for both managers so list views refresh
                BL.CourierManager.Observers.NotifyListUpdated();
                Observers.NotifyListUpdated();


                EmailService.NotifyCourierAssignedToOrder(s_dal, courierId, doOrder, distance);///תוספת

            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }

            Observers.NotifyListUpdated();
        }

        internal static void CompleteOrder(int requesterId, int courierId, int deliveryId, BO.OrderStatus finalStatus)
        {
            // Simulator guard at absolute start
            AdminManager.ThrowOnSimulatorIsRunning();

            try
            {
                DO.Delivery doDelivery;
                DO.Order doOrder;

                // read and update DAL entries under lock
                lock (AdminManager.BlMutex)
                {
                    doDelivery = s_dal.Delivery.Read(deliveryId) ?? throw new BO.BlDoesNotExistException("Delivery not found");

                    if (requesterId != 0 && doDelivery.CourierId != courierId)
                        throw new BO.BlInvalidActionException("You are not authorized to complete this delivery");

                    if (doDelivery.DeliveryEndTime != null)
                        throw new BO.BlInvalidActionException("This delivery is already completed");

                    var updatedDelivery = doDelivery with
                    {
                        DeliveryEndTime = AdminManager.GetClock(),
                        DeliveryFinalState = (DO.OrderStatus)finalStatus
                    };

                    s_dal.Delivery.Update(updatedDelivery);

                    doOrder = s_dal.Order.Read(doDelivery.OrderId) ?? throw new BO.BlDoesNotExistException("Order associated with delivery not found");
                }

                // notify observers outside lock
                OrderManager.Observers.NotifyItemUpdated(doDelivery.OrderId);
                Observers.NotifyItemUpdated(courierId);
                Observers.NotifyItemUpdated(doDelivery.OrderId);
                Observers.NotifyListUpdated();
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BO.BlDoesNotExistException("Data inconsistency error", ex);
            }
        }

        internal static async Task AssignOrderToCourierAsync(int requesterId, int courierId, int orderId, bool isManual = true)
        {
            // Simulator guard at absolute start
            if (isManual)
            {
                AdminManager.ThrowOnSimulatorIsRunning();
            }

            DO.Order doOrder;
            DO.Courier doCourier;
            bool isCourierBusy;

            // 1. read required DAL state under lock (no awaits inside)
            lock (AdminManager.BlMutex)
            {
                doOrder = s_dal.Order.Read(orderId) ?? throw new BlDoesNotExistException($"Order {orderId} not found");
                doCourier = s_dal.Courier.Read(courierId) ?? throw new BlDoesNotExistException($"Courier {courierId} not found");

                // בדיקה 1: האם השליח כבר נושא הזמנה פעילה?
                isCourierBusy = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime == null).Any();

                // בדיקה 2: האם השליח פעיל במערכת?
                if (!doCourier.IsActive)
                    throw new BlInvalidActionException("Cannot assign order to an inactive courier.");

                // בדיקה 3: האם ההזמנה עדיין פתוחה? (למנוע מרוץ תהליכונים)
                var deliveriesForOrder = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
                BO.OrderStatus orderStatus;
                if (!deliveriesForOrder.Any())
                {
                    orderStatus = BO.OrderStatus.Open;
                }
                else
                {
                    var last = deliveriesForOrder.OrderBy(d => d.DeliveryEndTime ?? d.DeliveryStartTime).Last();
                    if (last.DeliveryEndTime == null)
                        orderStatus = BO.OrderStatus.InProgress;
                    else
                    {
                        orderStatus = (BO.OrderStatus)last.DeliveryFinalState!;
                        if (orderStatus == BO.OrderStatus.CustomerRefused)
                            orderStatus = BO.OrderStatus.Open;
                    }
                }

                if (orderStatus != BO.OrderStatus.Open)
                    throw new BlInvalidActionException("Order is no longer available for pickup.");
            }


            // Throw exceptions about courier busy outside lock
            if (isCourierBusy)
                throw new BlInvalidActionException("Courier already has an active delivery in progress.");

            // 2. compute distance outside lock (async)
            double? distance = await CalculateActualDistanceAsync(doOrder, (BO.TransportType)doCourier.OrderType);

            if (distance > doCourier.MaximumDistanceToDelivery)
                throw new BlInvalidActionException($"Order is too far ({distance:F2} km) for this courier's limit ({doCourier.MaximumDistanceToDelivery} km).");

            // 3. write to DAL under lock
            lock (AdminManager.BlMutex)
            {
                // final check inside lock that nobody else assigned it
                if (s_dal.Delivery.ReadAll(d => d.OrderId == orderId && d.DeliveryEndTime == null).Any())
                    throw new BlInvalidActionException("Order was just assigned to another courier.");

                s_dal.Delivery.Create(new DO.Delivery(
                    id: 0,
                    orderId: orderId,
                    courierId: courierId,
                    deliveryType: doCourier.OrderType,
                    deliveryStartTime: AdminManager.GetClock(),
                    actualDistance: distance,
                    deliveryFinalState: null,
                    deliveryEndTime: null
                ));
            }

            // 4. notify outside lock
            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyListUpdated();
            BL.CourierManager.Observers.NotifyItemUpdated(courierId);


            EmailService.NotifyCourierAssignedToOrder(s_dal, courierId, doOrder, distance); //תוספת

        }

        internal static async Task<IEnumerable<ClosedDeliveryInList>> GetClosedDeliveriesAsync(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {
                List<DO.Delivery> deliveries;
                lock (AdminManager.BlMutex)
                {
                    deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryFinalState != null).ToList();
                }

                var resultList = new List<ClosedDeliveryInList>();

                foreach (var d in deliveries)
                {
                    DO.Order? order;
                    lock (AdminManager.BlMutex) { order = s_dal.Order.Read(d.OrderId); }

                    BO.OrderStatus? status = d.DeliveryFinalState != null ? (BO.OrderStatus)d.DeliveryFinalState : null;
                    BO.TransportType deliveryTransport = (BO.TransportType)(d.DeliveryType ?? 0);

                    // await בתוך הלולאה [cite: 678]
                    double? actualDistance = order != null ? await CalculateActualDistanceAsync(order, deliveryTransport) : null;

                    resultList.Add(new ClosedDeliveryInList
                    {
                        DeliveryId = d.Id,
                        OrderId = d.OrderId,
                        Status = status,
                        Address = order?.address ?? string.Empty,
                        BurgerOrderType = order != null ? (BO.BurgerOrderType?)order.OrderType : null,
                        ProcessingTime = OrderManager.GetProcessingTime(d.OrderId),
                        ActualDistance = actualDistance
                    });
                }
                return resultList;
            }
            catch (Exception ex)
            {
                throw new BO.BlInvalidActionException("Failed to load closed deliveries", ex);
            }
        }

        // Modified: return only orders whose current BL status is OPEN
        internal static async Task<IEnumerable<OpenOrderInList>> GetOpenOrdersAsync(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {
                BO.Courier thisCourier = CourierManager.GetCourier(requesterId, courierId);

                // 1. שליפת הנתונים מה-DAL בתוך נעילה קצרה [cite: 321, 353]
                List<DO.Order> orders;
                lock (AdminManager.BlMutex)
                {
                    orders = s_dal.Order.ReadAll().ToList();
                }

                var resultList = new List<OpenOrderInList>();

                // 2. לולאה אסינכרונית מחוץ לנעילה 
                foreach (var o in orders)
                {
                    // בדיקת סטטוס פנימית
                    if (OrderManager.GetOrderStatus(o.Id) != BO.OrderStatus.Open) continue;

                    // 3. חישוב מרחק אסינכרוני (Async all the way) [cite: 141, 678]
                    double? dist = await CalculateActualDistanceAsync(o, thisCourier.TransportType);

                    // חוק 6: סינון לפי מגבלת המרחק של השליח
                    if (dist > thisCourier.MaxDistance) continue;

                    resultList.Add(new OpenOrderInList
                    {
                        OrderId = o.Id,
                        DeliveryAddress = o.address,
                        Status = BO.OrderStatus.Open,
                        CustomerName = o.OrdererFullName,
                        AirDistance = OrderManager.GetAirDistance(o),
                        ActualDistance = dist,
                        TimeRemaining = OrderManager.GetTimeRemaining(o, null),
                    });
                }
                return resultList;
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to load open orders", ex);
            }
        }


        /// <summary>
        /// מחשב את מרחק הנסיעה בפועל מהחברה לכתובת ההזמנה.
        /// </summary>
        internal static async Task<double?> CalculateActualDistanceAsync(DO.Order order, BO.TransportType transportType)
        {
            double? shopLat;
            double? shopLon;

            // --- שלב 5 ד': נעילה קצרה רק לצורך שליפת נתוני התצורה ---
            lock (AdminManager.BlMutex)
            {
                shopLat = s_dal.Config.Latitude;
                shopLon = s_dal.Config.Longtitude;
            }

            // שים לב: ה-await מתבצע מחוץ ל-lock! 
            // זה מונע מצב שבו כל המערכת קופאת בזמן שמחכים לתשובה מהשרת של LocationIQ.
            double customerLat = order.Latitude;
            double customerLon = order.Longitude;

            // קריאה למתודת הרשת האסינכרונית
            return await Tools.GetActualDistanceAsync(shopLat, shopLon, customerLat, customerLon, transportType);
        }



        /// <summary>
        /// מחשב את הנסיעה בפועל מהחברה לכתובת ההזמנה (ההבדל בין המתודה הזו למתודה שמעליה זה שהיא מחזירה double ולא טיפוס אחר)
        /// </summary>
        /// <param name="doOrder"></param>
        /// <param name="transportType"></param>
        /// <returns></returns>
        internal static double? CalculateActualDistance(DO.Order doOrder, BO.TransportType transportType) =>
            CalculateActualDistanceAsync(doOrder, transportType).GetAwaiter().GetResult();





        /// <summary>
        /// מחזירה את כמות המשלוחים שבוצעו (או משויכים) להזמנה ספציפית
        /// </summary>
        /// <param name="orderId">מזהה ההזמנה</param>
        /// <returns>מספר המשלוחים</returns>
        internal static int GetAmountOfDeliveries(int orderId)
        {
            // שליפת כל המשלוחים ששייכים להזמנה הזו וספירתם
            // (שימוש ב-ReadAll עם תנאי סינון הוא יעיל יותר מאשר שליפת הכל ואז סינון)
            lock (AdminManager.BlMutex)
            {
                return s_dal.Delivery.ReadAll(d => d.OrderId == orderId).Count(); 
            }
        }


        /// <summary>
        /// מחזירה את מזהה המשלוח (אם קיים) עבור הזמנה ספציפית
        /// </summary>
        /// <param name="orderId">מזהה ההזמנה</param>
        /// <returns>מזהה המשלוח או null</returns>
        internal static int? GetDeliveryId(int orderId)
        {
            // חיפוש משלוח שה-OrderId שלו תואם
            // שימוש ב-? כדי להחזיר null אם לא נמצא כלום

            lock (AdminManager.BlMutex)
            {
                return s_dal.Delivery.ReadAll(d => d.OrderId == orderId).FirstOrDefault()?.Id;
            }
        }


        // <summary>
        /// מחשבת את הזמן שנותר להזמנה עד שתחשב כ"באיחור".
        /// </summary>
        /// <param name="order">אובייקט ההזמנה (DO)</param>
        /// <param name="delivery">אובייקט המשלוח (DO) - יכול להיות null אם אין עדיין</param>
        /// <returns>TimeSpan המייצג את הזמן שנותר (שלילי אם כבר באיחור, 0 אם הסתיים)</returns>
        internal static TimeSpan GetTimeRemaining(DO.Order order, DO.Delivery? delivery)
        {
            // 1. אם המשלוח כבר הסתיים (יש לו זמן סיום), אין "זמן נותר"
            // הבדיקה הזו על אובייקטים שכבר נמצאים בזיכרון (פרמטרים) לא דורשת נעילה
            if (delivery?.DeliveryEndTime != null)
            {
                return TimeSpan.Zero;
            }

            TimeSpan maxSupplyRange;
            DateTime currentClock;

            // --- שלב 5 ד': מניעה הדדית (Lock) ---
            // אנחנו נועלים כדי לשלוף נתוני קונפיגורציה ושעון בצורה מסונכרנת
            lock (AdminManager.BlMutex)
            {
                maxSupplyRange = s_dal.Config.MaxTimeSupllyRange;
                currentClock = AdminManager.GetClock(); // קריאת השעון המעודכן בתוך הנעילה
            }

            // 2. חישוב זמן האספקה המירבי (דד-ליין) מחוץ לנעילה
            // הנוסחה: זמן יצירת ההזמנה + טווח הזמן המוגדר
            DateTime maxSupplyTime = order.OrderTimeStart + maxSupplyRange;

            // 3. חישוב ההפרש בין הדד-ליין לזמן הנוכחי
            return maxSupplyTime - currentClock;
        }

        internal static double GetAirDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // רדיוס כדור הארץ בק"מ
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double angle) => angle * Math.PI / 180.0;

        /// <summary>
        /// חישוב מרחק אווירי לפי כתובת הלקוח וכתובת החברה.
        /// </summary>
        internal static double GetAirDistance(DO.Order o)
        {
            double? shopLat, shopLon;

            lock (AdminManager.BlMutex)
            {
                shopLat = s_dal.Config.Latitude;
                shopLon = s_dal.Config.Longtitude;
            }

            if (shopLat == null || shopLon == null) return 0;

            // הקריאה למתודה המחשבת היא מתמטית טהורה, אין צורך בנעילה סביבה
            return OrderManager.GetAirDistance(shopLat.Value, shopLon.Value, o.Latitude, o.Longitude);
        }

        /// <summary>
        /// חישוב סטטוס עמידה בלו"ז לפי זמני מערכת והגדרות Config.
        /// </summary>
        internal static BO.ScheduleStatus GetScheduleStatus(DO.Order o)
        {
            // משתנים מקומיים לשמירת "צילום מצב" מה-DAL
            DateTime effectiveEndTime;
            TimeSpan maxTime;
            TimeSpan riskRange;
            DO.Delivery? delivery = null;

            // --- שלב 5 ד': נעילה לצורך מניעה הדדית ---
            lock (AdminManager.BlMutex)
            {
                // 1. שליפת זמנים וקונפיגורציה בבת אחת
                effectiveEndTime = AdminManager.GetClock();
                maxTime = s_dal.Config.MaxTimeSupllyRange;
                riskRange = s_dal.Config.RiskRange;

                // 2. בדיקה אם קיים משלוח בתוך אותה נעילה
                // הערה: עדיף לממש את הלוגיקה של GetDeliveryId כאן ישירות כדי לא לפתוח lock נוסף
                int? deliveryId = s_dal.Delivery.ReadAll(d => d.OrderId == o.Id).FirstOrDefault()?.Id;

                if (deliveryId.HasValue)
                {
                    delivery = s_dal.Delivery.Read(deliveryId.Value);
                }
            }

            // --- החישוב הלוגי מתבצע מחוץ לנעילה (לביצועים טובים יותר) ---

            // אם המשלוח הסתיים, נקודת הסיום לחישוב היא זמן הסיום האמיתי שלו
            if (delivery != null && delivery.DeliveryEndTime.HasValue)
            {
                effectiveEndTime = delivery.DeliveryEndTime.Value;
            }

            // חישוב משך הזמן שעבר מרגע תחילת ההזמנה ועד נקודת הסיום
            var elapsed = effectiveEndTime - o.OrderTimeStart;

            // החזרת הסטטוס לפי הספים
            if (elapsed > maxTime)
                return BO.ScheduleStatus.Late;

            if (elapsed > riskRange)
                return BO.ScheduleStatus.InRisk;

            return BO.ScheduleStatus.OnTime;
        }



        /// <summary>
        /// Returns the OrderStatus for the given order id.
        /// Logic:
        /// - No deliveries => Open
        /// - Latest delivery exists and has no final state => InProgress
        /// - Latest delivery has final state => map to Delivered/CustomerRefused/Canceled
        /// </summary>
        internal static BO.OrderStatus GetOrderStatus(int orderId)
        {
            try
            {
                DO.Order? order;
                List<DO.Delivery> deliveries;

                // --- שלב 5 ד': מניעה הדדית (Lock) ---
                // אנחנו מבצעים את כל הגישות ל-DAL בבלוק אחד כדי להבטיח עקביות
                lock (AdminManager.BlMutex)
                {
                    order = s_dal.Order.Read(orderId);

                    // חובה: ToList() בתוך ה-lock כדי למנוע טעינה נדחית (Lazy Loading) מחוץ לנעילה
                    deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
                }

                // בדיקת קיום מחוץ לנעילה
                if (order == null)
                    throw new BlDoesNotExistException($"Order {orderId} not found");

                // אם אין משלוחים בכלל - ההזמנה חדשה ופתוחה
                if (!deliveries.Any())
                    return BO.OrderStatus.Open;

                // --- עיבוד הלוגיקה מחוץ לנעילה ---

                // בחירת המשלוח האחרון (לפי זמן סיום, ואם אין - לפי זמן התחלה)
                var last = deliveries
                    .OrderBy(d => d.DeliveryEndTime ?? d.DeliveryStartTime)
                    .Last();

                // אם למשלוח האחרון אין זמן סיום - הוא עדיין בטיפול
                if (last.DeliveryEndTime == null)
                    return BO.OrderStatus.InProgress;

                // מיפוי הסטטוס הסופי של המשלוח לסטטוס ההזמנה
                // (בהנחה ש-DeliveryFinalState אינו null אם יש EndTime)
                var final = (BO.OrderStatus)last.DeliveryFinalState!;

                // לוגיקת ה"פתיחה מחדש": אם המשלוח האחרון נכשל, ההזמנה חוזרת להיות Open
                if (final == BO.OrderStatus.CustomerRefused)
                {
                    return BO.OrderStatus.Open;
                }

                return final; // יחזיר Delivered/Cancelled/etc.
            }
            catch (Exception ex)
            {
                // שמירה על החריגה המקורית אם היא כבר מסוג BL
                if (ex is BlDoesNotExistException) throw;

                throw new BlInvalidActionException("Failed to determine order status", ex);
            }
        }

        /// <summary>
        /// Returns total processing time for an order.
        /// Definition: if the order has at least one completed delivery (DeliveryEndTime != null),
        /// processing time = time between order.OrderTimeStart and the latest delivery end time.
        /// If there are no completed deliveries, returns TimeSpan.Zero.
        /// </summary>
        internal static TimeSpan GetProcessingTime(int orderId)
        {
            try
            {
                DO.Order? order;
                List<DO.Delivery> completedDeliveries;

                // --- שלב 5 ד': מניעה הדדית (Lock) ---
                // פותחים נעילה אחת ושולפים את כל מה שצריך מה-DAL בבת אחת
                lock (AdminManager.BlMutex)
                {
                    order = s_dal.Order.Read(orderId);

                    // חובה לבצע .ToList() בתוך ה-lock כדי שהנתונים יישלפו פיזית מהקובץ/רשימה
                    completedDeliveries = s_dal.Delivery
                        .ReadAll(d => d.OrderId == orderId && d.DeliveryEndTime != null)
                        .ToList();
                }

                // בדיקה מחוץ לנעילה
                if (order == null)
                    throw new BlDoesNotExistException("Order not found");

                if (!completedDeliveries.Any())
                    return TimeSpan.Zero;

                // --- חישובים לוגיים מחוץ לנעילה ---

                // מציאת זמן הסיום המאוחר ביותר מבין המשלוחים שהסתיימו
                DateTime lastEnd = completedDeliveries.Max(d => d.DeliveryEndTime!.Value);

                // חישוב זמן העיבוד הכולל
                var processing = lastEnd - order.OrderTimeStart;

                // הגנה מפני זמנים שליליים (במקרה של נתוני אתחול לא תקינים)
                return processing < TimeSpan.Zero ? TimeSpan.Zero : processing;
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order or delivery not found", ex);
            }
            catch (Exception ex)
            {
                // אם זו כבר חריגת BL, פשוט נזרוק אותה הלאה
                if (ex is BlDoesNotExistException) throw;

                throw new BlInvalidActionException("Failed to calculate processing time", ex);
            }
        }



        public static List<OrderInList> FilterOrdersByStatus(
    IEnumerable<OrderInList> orders,
    OrderStatus status)
        {
            if (orders == null) return new List<OrderInList>();

            // אם יש לך ערך "All" ב-OrderStatus, אפשר להשאיר הכל:
            if (status == OrderStatus.All)
                return orders.ToList();

            return orders
                .Where(o => o.Status == status)
                .ToList();
        }



        public static IEnumerable<OrderInList> SortOrders(
    IEnumerable<OrderInList> orders,
    OrderSortField sortField)
        {
            if (orders == null) return Enumerable.Empty<OrderInList>();

            return sortField switch
            {
                OrderSortField.byID =>
                    orders.OrderBy(o => o.OrderId),

                OrderSortField.byName =>
                    orders.OrderBy(o => o.CustomerName ?? string.Empty),

                OrderSortField.byDistanceFromTheResturant =>
                    orders.OrderBy(o => o.AirDistance),

                _ => orders
            };
        }



        public static async Task<(double lat, double lon)?> GetCoordinatesFromAddressAsync(string address)
        {
            // הגנה: אם הכתובת ריקה, אין טעם לפנות לשרת
            if (string.IsNullOrWhiteSpace(address)) return null;

            string apiKey = "pk.592b4258472af2d086cfd92082edb4a6";

            // חשוב: קידוד הכתובת כדי לטפל ברווחים ותווים מיוחדים ב-URL
            string encodedAddress = Uri.EscapeDataString(address);
            string url = $"https://us1.locationiq.com/v1/search?key={apiKey}&q={encodedAddress}&format=json";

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
                            // LocationIQ מחזיר מערך של תוצאות. ניקח את הראשונה
                            var firstResult = doc.RootElement[0];

                            // המרת המחרוזות "lat" ו-"lon" למספרים מסוג double
                            double lat = double.Parse(firstResult.GetProperty("lat").GetString(), System.Globalization.CultureInfo.InvariantCulture);
                            double lon = double.Parse(firstResult.GetProperty("lon").GetString(), System.Globalization.CultureInfo.InvariantCulture);

                            return (lat, lon);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // חוק 2: הודעה ברורה בשפה אנושית
                throw new Exception("לא ניתן היה לאתר את המיקום הגיאוגרפי של הכתובת שהוזנה. וודא שהכתובת תקינה.");
            }

            return null;
        }
    }
}
