using BL;
using BO;
using DalApi;
using System.Linq;
using System.Text.Json;
using System.Diagnostics;
using System.Threading;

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
                if (requesterId != s_dal.Config.bossId)
                    throw new BlInvalidActionException("Only the manager can view statistics");

                var orders = s_dal.Order.ReadAll();
                int open = orders.Count();
                return new int[] { open };
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to calculate order statistics", ex);
            }
        }

        internal static IEnumerable<OrderInList> GetOrders(int requesterId, OrderStatus? filterBy = null, object? filterValue = null, OrderStatus? sortBy = null)
        {
            try // need to change method
            {
                if (requesterId != s_dal.Config.bossId)
                    throw new BlInvalidActionException("Only the manager can view orders");

                var orders = s_dal.Order.ReadAll();

                var list = orders.Select(o => new OrderInList
                {
                    CustomerName = o.OrdererFullName,
                    DeliveryId = OrderManager.GetDeliveryId(o.Id),
                    OrderId = o.Id,
                    BurgerOrderType = (BurgerOrderType)o.OrderType,
                    AirDistance = OrderManager.GetAirDistance(o),
                    Status = OrderManager.GetOrderStatus(o.Id),
                    ScheduleStatus = OrderManager.GetScheduleStatus(o),
                    TimeRemaining = OrderManager.GetTimeRemaining(o, null),
                    ProcessingTime = OrderManager.GetProcessingTime(o.Id),
                    AmountOfDeliveries = OrderManager.GetAmountOfDeliveries(o.Id)
                });

                return list;
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to load order list", ex);
            }
        }

        internal static Order GetOrder(int requesterId, int orderId)
        {
            try
            {
                var o = s_dal.Order.Read(orderId)
                    ?? throw new BlDoesNotExistException("Order not found");


                return ConvertToBO(o);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }
        }

        /// <summary>
        /// ממירה אובייקט DO.Order ל-BO.Order מלא.
        /// </summary>
        private static Order ConvertToBO(DO.Order o)
        {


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
                Deliveries = s_dal.Delivery
                    .ReadAll(d => d.OrderId == o.Id)
                    .Select(d => new DeliveryPerOrderInList
                    {
                        DeliveryId = d.Id,
                        CourierId = d.CourierId,
                        CourierName = s_dal.Courier.Read(d.CourierId).Name,
                        TransportType = (TransportType)d.DeliveryType,
                        StartTime = d.DeliveryStartTime,
                        EndTime = d.DeliveryEndTime,
                        Status = d.DeliveryFinalState != null ? (OrderStatus)d.DeliveryFinalState : null,
                        ProcessingTime=(d.DeliveryEndTime)-d.DeliveryStartTime
                    })
                    .ToList(),
            };
        }

        internal static void UpdateOrder(int requesterId, Order order)
        {
            try
            {
                var existing = s_dal.Order.Read(order.Id);
                if (existing == null)
                    throw new BlDoesNotExistException("Order not found for update");



                //קוד שבודק שסטטוס ההזמנה או לא הסתיים כי אחרת אי אפשר לשנות
                if (order.CurrentStatus != OrderStatus.Open)
                {
                    throw new BlInvalidActionException("Only open orders can be updated");
                }

                s_dal.Order.Update(new DO.Order(order.Id,
                    (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                    order.DeliveryAddress, order.Latitude, order.Longitude,
                    order.CustomerName, order.CustomerPhone ,order.OrderCreationTime));
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }

            Observers.NotifyItemUpdated(order.Id);
        }

        internal static void AddOrder(int requesterId, Order order)
        {
            try
            {
                if (requesterId != s_dal.Config.bossId)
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
        }


        /// <summary>
        /// לא מוחק את ההזמנה אלא רק משנה את הססטוס שלה ל - cancellOrder
        /// </summary>
        /// <param name="requesterId"></param>
        /// <param name="orderId"></param>
        /// <exception cref="BlDoesNotExistException"></exception>
        internal static void CancelOrder(int requesterId, int orderId)
        {
            try
            {
                // הרשאות: רק מנהל
                if (requesterId != s_dal.Config.bossId)
                    throw new BlInvalidActionException("Only the manager can cancel orders");

                var order = s_dal.Order.Read(orderId);
                if (order == null)
                    throw new BlDoesNotExistException("Order not found");

                var status = OrderManager.GetOrderStatus(orderId);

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

                // 2. אימות הרשאות (שלב 6)
                // רק אדמין או השליח עצמו יכולים לבצע את ההקצאה
                //if (requesterId != 0 && requesterId != courierId)
                //    throw new BlInvalidActionException("You are not authorized to assign this order");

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
                throw new BlDoesNotExistException("Data inconsistency error", ex);
            }

        }

        internal static void CompleteOrder(int requesterId, int courierId, int deliveryId, BO.OrderStatus finalStatus)
        {
            try
            {
                // 1. שליפת המשלוח ובדיקת קיום
                var doDelivery = s_dal.Delivery.Read(deliveryId)
                    ?? throw new BO.BlDoesNotExistException("Delivery not found");

                // 2. אימות: רק השליח המשויך (או מנהל) יכול לסגור את ההזמנה
                if (requesterId != 0 && doDelivery.CourierId != courierId)
                    throw new BO.BlInvalidActionException("You are not authorized to complete this delivery");

                // 3. אימות: האם המשלוח כבר סגור?
                if (doDelivery.DeliveryEndTime != null)
                    throw new BO.BlInvalidActionException("This delivery is already completed");

                // --- שלב הביצוע ב-DAL ---

                // 4. עדכון ישות המשלוח (Delivery) עם זמן סיום וסטטוס סופי
                var updatedDelivery = doDelivery with
                {
                    DeliveryEndTime = AdminManager.GetClock(),
                    DeliveryFinalState = (DO.OrderStatus)finalStatus
                };
                s_dal.Delivery.Update(updatedDelivery);

                // 5. עדכון ישות ההזמנה (Order) - קריטי לחישוב הסטטוס ב-BL
                var doOrder = s_dal.Order.Read(doDelivery.OrderId)
                    ?? throw new BO.BlDoesNotExistException("Order associated with delivery not found");



                // 6. הודעה למשקיפים כדי לרענן את ה-UI
                // notify courier observers about courier change
                BL.CourierManager.Observers.NotifyItemUpdated(courierId);

                // notify order observers about order change
                Observers.NotifyItemUpdated(doDelivery.OrderId);

                // trace
                Debug.WriteLine($"[OrderManager] CompleteOrder: notifying. OrderManager.Observers hash={Observers.GetHashCode()}, CourierManager.Observers hash={BL.CourierManager.Observers.GetHashCode()} (Thread {Thread.CurrentThread.ManagedThreadId})");

                // update lists for both managers
                BL.CourierManager.Observers.NotifyListUpdated();
                Observers.NotifyListUpdated();

            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BO.BlDoesNotExistException("Data inconsistency error", ex);
            }

        }

        internal static IEnumerable<ClosedDeliveryInList> GetClosedDeliveries(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {
                // fetch DO deliveries that have a final state (use DO enum values)
                var deliveries = s_dal.Delivery.ReadAll(d =>
                    d.CourierId == courierId &&
                    d.DeliveryFinalState != null);

                var list = deliveries.Select(d =>
                {
                    // safe read of related order (may be null in inconsistent data)
                    var order = s_dal.Order.Read(d.OrderId);

                    // safe mapping of DO delivery final state -> BO.OrderStatus (nullable)
                    BO.OrderStatus? status = null;
                    if (d.DeliveryFinalState != null)
                    {
                        try
                        {
                            status = (BO.OrderStatus)Convert.ToInt32(d.DeliveryFinalState);
                        }
                        catch
                        {
                            // try parse by name as fallback
                            Enum.TryParse<BO.OrderStatus>(d.DeliveryFinalState.ToString(), out var st);
                            status = st;
                        }
                    }

                    // safe mapping of delivery transport type -> BO.TransportType
                    BO.TransportType deliveryTransport = BO.TransportType.Foot; // default fallback
                    if (d.DeliveryType != null)
                    {
                        try
                        {
                            // unbox numeric value then cast
                            int underlying = Convert.ToInt32(d.DeliveryType);
                            if (Enum.IsDefined(typeof(BO.TransportType), underlying))
                                deliveryTransport = (BO.TransportType)underlying;
                            else
                            {
                                // fallback by name
                                Enum.TryParse<BO.TransportType>(d.DeliveryType.ToString(), out deliveryTransport);
                            }
                        }
                        catch
                        {
                            // ignore and keep default
                        }
                    }

                    // actual distance: use stored value if present, otherwise null or 0 per your UI needs
                    double? actualDistance = d.ActualDistance;

                    // processing time: if end time present compute diff, otherwise zero
                    TimeSpan processing = OrderManager.GetProcessingTime(d.OrderId);

                    return new ClosedDeliveryInList
                    {
                        DeliveryId = d.Id,
                        OrderId = d.OrderId,
                        Status = status,
                        Address = order?.address ?? string.Empty,
                        BurgerOrderType = order != null ? (BO.BurgerOrderType?)order.OrderType : null,
                        ProcessingTime = processing,
                       ActualDistance= OrderManager.CalculateActualDistance(order, deliveryTransport)
                    };
                });

                // optional filter by final order status (BO)
                if (filterBy.HasValue)
                    list = list.Where(d => d.Status == filterBy.Value);

                return list.ToList();
            }
            catch (Exception ex)
            {
                throw new BO.BlInvalidActionException("Failed to load closed deliveries", ex);
            }
        }

        // Modified: return only orders whose current BL status is OPEN
        internal static IEnumerable<OpenOrderInList> GetOpenOrders(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {

                BO.Courier thisCourier = CourierManager.GetCourier(requesterId, courierId);
                // read all orders once
                var orders = s_dal.Order.ReadAll()
                .Where(o => OrderManager.GetOrderStatus(o.Id) == BO.OrderStatus.Open)
                .Where(o =>
                {
                    double? dist = OrderManager.CalculateActualDistance(o, thisCourier.TransportType);
                    return dist <= thisCourier.MaxDistance; // חוק 6: הצגת רק מה שמתחת למגבלה
                });



                var list = orders.Select(o => new OpenOrderInList
                {
                    OrderId = o.Id,
                    DeliveryAddress = o.address,
                    Status = OrderManager.GetOrderStatus(o.Id),
                    CustomerName = o.OrdererFullName,
                    AirDistance = OrderManager.GetAirDistance(o),
                    ActualDistance = OrderManager.CalculateActualDistance(o, thisCourier.TransportType), /// כאן צריך להשתמש ב Google map
                    TimeRemaining = OrderManager.GetTimeRemaining(o, null),
                });

                return list;
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to load open orders", ex);
            }
        }


        /// <summary>
        /// מחשב את מרחק הנסיעה בפועל מהחברה לכתובת ההזמנה.
        /// </summary>
        internal static double? CalculateActualDistance(DO.Order order, BO.TransportType transportType)
        {
            // 1. שליפת מיקום החברה מהקונפיגורציה
            double? shopLat = s_dal.Config.Latitude;
            double? shopLon = s_dal.Config.Longtitude;

            // 2. קואורדינטות היעד מההזמנה
            double customerLat = order.Latitude;
            double customerLon = order.Longitude;

            // 3. שליחה לחישוב עם סוג התחבורה
            return Tools.GetActualDistance(shopLat, shopLon, customerLat, customerLon, transportType);
        }

        /// <summary>
        /// מחזירה את כמות המשלוחים שבוצעו (או משויכים) להזמנה ספציפית
        /// </summary>
        /// <param name="orderId">מזהה ההזמנה</param>
        /// <returns>מספר המשלוחים</returns>
        internal static int GetAmountOfDeliveries(int orderId)
        {
            // שליפת כל המשלוחים ששייכים להזמנה הזו וספירתם
            // (שימוש ב-ReadAll עם תנאי סינון הוא יעיל יותר מאשר שליפת הכל ואז סינון)
            return s_dal.Delivery.ReadAll(d => d.OrderId == orderId).Count();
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
            return s_dal.Delivery.ReadAll(d => d.OrderId == orderId).FirstOrDefault()?.Id;
        }


        // <summary>
        /// מחשבת את הזמן שנותר להזמנה עד שתחשב כ"באיחור".
        /// </summary>
        /// <param name="order">אובייקט ההזמנה (DO)</param>
        /// <param name="delivery">אובייקט המשלוח (DO) - יכול להיות null אם אין עדיין</param>
        /// <returns>TimeSpan המייצג את הזמן שנותר (שלילי אם כבר באיחור, 0 אם הסתיים)</returns>
        internal static TimeSpan GetTimeRemaining(DO.Order order, DO.Delivery? delivery)
        {
            // 1. אם המשלוח כבר הסתיים (יש לו זמן סיום), אין "זמן נותר" (לפי הטבלה: 00:00:00)
            if (delivery?.DeliveryEndTime != null)
            {
                return TimeSpan.Zero;
            }

            // 2. חישוב זמן האספקה המירבי (דד-ליין)
            // הנוסחה: זמן יצירת ההזמנה + טווח הזמן המוגדר בקונפיגורציה
            DateTime maxSupplyTime = order.OrderTimeStart + s_dal.Config.MaxTimeSupllyRange;

            // 3. חישוב ההפרש בין הדד-ליין לזמן הנוכחי (שעון המערכת)
            // תוצאה חיובית = נותר זמן. תוצאה שלילית = באיחור.
            return maxSupplyTime - AdminManager.GetClock();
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
            if (s_dal.Config.Latitude == null || s_dal.Config.Longtitude == null)
                return 0;

            return OrderManager.GetAirDistance(
                s_dal.Config.Latitude.Value, s_dal.Config.Longtitude.Value,
                o.Latitude, o.Longitude);
        }

        /// <summary>
        /// חישוב סטטוס עמידה בלו"ז לפי זמני מערכת והגדרות Config.
        /// </summary>
        internal static BO.ScheduleStatus GetScheduleStatus(DO.Order o)
        {
            // 1. קביעת "נקודת הסיום" לחישוב באופן בטוח
            DateTime effectiveEndTime = s_dal.Config.Clock; // ברירת מחדל: השעון הנוכחי

            int? deliveryId = GetDeliveryId(o.Id);

            if (deliveryId.HasValue)
            {
                var delivery = s_dal.Delivery.Read(deliveryId.Value);

                // בדיקה שהמשלוח אכן קיים ב-DAL ושיש לו זמן סיום
                if (delivery != null && delivery.DeliveryEndTime.HasValue)
                {
                    effectiveEndTime = delivery.DeliveryEndTime.Value;
                }
            }

            // 2. חישוב משך הזמן שעבר מרגע תחילת ההזמנה ועד נקודת הסיום
            var elapsed = effectiveEndTime - o.OrderTimeStart;

            var maxTime = s_dal.Config.MaxTimeSupllyRange;
            var riskRange = s_dal.Config.RiskRange;

            // 3. החזרת הסטטוס לפי הספים (שימוש ב-Logic הקיים)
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
                var order = s_dal.Order.Read(orderId)
                    ?? throw new BlDoesNotExistException("Order not found");

                var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();

                // אם אין משלוחים בכלל - ההזמנה חדשה ופתוחה
                if (!deliveries.Any())
                    return BO.OrderStatus.Open;

                // בחירת המשלוח האחרון (לפי זמן סיום, ואם אין - לפי זמן התחלה)
                var last = deliveries
                    .OrderBy(d => d.DeliveryEndTime ?? d.DeliveryStartTime)
                    .Last();

                // אם למשלוח האחרון אין זמן סיום - הוא עדיין בטיפול
                if (last.DeliveryEndTime == null)
                    return BO.OrderStatus.InProgress;

                // מיפוי הסטטוס הסופי של המשלוח לסטטוס ההזמנה
                var final = (BO.OrderStatus)last.DeliveryFinalState!;

                // לוגיקת ה"פתיחה מחדש": אם המשלוח האחרון נכשל, ההזמנה חוזרת להיות Open
                if (final == BO.OrderStatus.CustomerRefused)
                {
                    return BO.OrderStatus.Open;
                }

                return final; // יחזיר Delivered עבור הצלחה
            }
            catch (Exception ex)
            {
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
                var order = s_dal.Order.Read(orderId)
                    ?? throw new BlDoesNotExistException("Order not found");

                // all deliveries for this order that have an end time (completed)
                var completedDeliveries = s_dal.Delivery
                    .ReadAll(d => d.OrderId == orderId && d.DeliveryEndTime != null)
                    .ToList();

                if (!completedDeliveries.Any())
                    return TimeSpan.Zero;

                // latest end time among completed deliveries
                DateTime lastEnd = completedDeliveries.Max(d => d.DeliveryEndTime!.Value);

                var processing = lastEnd - order.OrderTimeStart;

                // never return negative times
                return processing < TimeSpan.Zero ? TimeSpan.Zero : processing;
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order or delivery not found", ex);
            }
            catch (Exception ex)
            {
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



        public static (double lat, double lon)? GetCoordinatesFromAddress(string address)
        {
            // הגנה: אם הכתובת ריקה, אין טעם לפנות לשרת
            if (string.IsNullOrWhiteSpace(address)) return null;



            string apiKey = "pk.592b4258472af2d086cfd92082edb4a6";

            // חשוב: קידוד הכתובת כדי לטפל ברווחים ותווים מיוחדים ב-URL
            string encodedAddress = Uri.EscapeDataString(address);
            string url = $"https://us1.locationiq.com/v1/search?key={apiKey}&q={encodedAddress}&format=json";

            try
            {
                // שימוש ב-handler שעוקף בעיות SSL כפי שעשית במתודה הקודמת
                var handler = new HttpClientHandler() { ServerCertificateCustomValidationCallback = (m, c, ch, e) => true };

                using (HttpClient client = new HttpClient(handler))
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "TalBazBurgerApp");
                    var response = Task.Run(() => client.GetAsync(url)).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = response.Content.ReadAsStringAsync().Result;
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

        //internal static async Task<(double? lat, double? lon)> GetCoordinatesAsync(string address)
        //{

        //}
    }
}
