using BO;
using DalApi;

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
                WeightOfDelivery = (int)(o.OrderWeight ?? 0),
                OrderCreationTime = o.OrderTimeStart,
                CurrentStatus = OrderManager.GetOrderStatus(o.Id),
                ScheduleStatus = OrderManager.GetScheduleStatus(o)
            };
        }

        internal static void UpdateOrder(int requesterId, Order order)
        {
            try
            {
                var existing = s_dal.Order.Read(order.Id);
                if (existing == null)
                    throw new BlDoesNotExistException("Order not found for update");

                s_dal.Order.Update(new DO.Order(order.Id,
                    (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                    order.DeliveryAddress, order.Latitude, order.Longitude,
                    order.CustomerName, order.CustomerPhone,
                    order.WeightOfDelivery, order.OrderCreationTime));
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
                    order.CustomerName, order.CustomerPhone,
                    order.WeightOfDelivery, s_dal.Config.Clock));
            }
            catch (DO.DalAlreadyExistException ex)
            {
                throw new BlAlreadyExistsException("Order already exists", ex);
            }

            Observers.NotifyListUpdated();
        }

        internal static void CancelOrder(int requesterId, int orderId)
        {
            try
            {
                var order = s_dal.Order.Read(orderId);
                if (order == null)
                    throw new BlDoesNotExistException("Order not found");

                // ניתן לבטל רק אם ההזמנה לא בטיפול ולא סגורה
                s_dal.Order.Delete(orderId);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order not found", ex);
            }
            Observers.NotifyListUpdated();
        }

        internal static void AssignOrderToCourier(int requesterId, int courierId, int orderId)
        {
            try
            {
                var order = s_dal.Order.Read(orderId)
                    ?? throw new BlDoesNotExistException("Order not found");
                var courier = s_dal.Courier.Read(courierId)
                    ?? throw new BlDoesNotExistException("Courier not found");

                // יצירת רשומת משלוח חדשה
                double airDistance = OrderManager.GetAirDistance(order);
                s_dal.Delivery.Create(new DO.Delivery(
                    id: 0,
                    orderId: order.Id,
                    courierId: courier.Id,
                    deliveryType: (DO.TransportType)courier.OrderType,
                    deliveryStartTime: AdminManager.GetClock(),
                    actualDistance: airDistance,
                    deliveryFinalState: null,
                    deliveryEndTime: null
                ));

            }
            catch (DO.DalAlreadyExistException ex)
            {
                throw new BlAlreadyExistsException("Delivery already exists", ex);
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to assign order to courier", ex);
            }
            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyItemUpdated(courierId);
        }

        internal static void CompleteOrder(int requesterId, int courierId, int deliveryId)
        {
            try
            {
                var delivery = s_dal.Delivery.Read(deliveryId)
                    ?? throw new BlDoesNotExistException("Delivery not found");

                // עדכון זמני סיום
                DateTime endTime = AdminManager.GetClock();
                double processingTime = (endTime - delivery.DeliveryStartTime).TotalMinutes;

                // עדכון הסטטוס
                delivery.DeliveryEndTime = endTime;
                delivery.DeliveryFinalState = BO.DeliveryFinalStatus.Delivered;

                // עדכון הזמנה מתאימה
                var order = s_dal.Order.Read(delivery.OrderId);
                if (order != null)
                {
                    // כאן נוכל לחשב עמידה בלו"ז
                    OrderStatus status = OrderStatus.Delivered;
                    s_dal.Order.Update(order with { OrderType = order.OrderType });
                }
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Delivery not found", ex);
            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to complete order", ex);
            }

        }

        internal static IEnumerable<ClosedDeliveryInList> GetClosedDeliveries(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {

                var deliveries = s_dal.Delivery.ReadAll().Where(d => d.CourierId == courierId && d.DeliveryFinalState != null);
                return deliveries.Select(d => new ClosedDeliveryInList
                {

                    DeliveryId = d.Id,

                    OrderId = d.OrderId,

                    Status = (DeliveryFinalStatus)d.DeliveryFinalState!,

                    ActualDistance = OrderManager.CalculateActualDistance(null),

                    ProcessingTime = OrderManager.GetProcessingTime(d.OrderId)

                });

            }
            catch (Exception ex)
            {
                throw new BlInvalidActionException("Failed to load closed deliveries", ex);
            }
        }

        internal static IEnumerable<OpenOrderInList> GetOpenOrders(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        {
            try
            {
                var orders = s_dal.Order.ReadAll();

                var list = orders.Select(o => new OpenOrderInList
                {
                    OrderId = o.Id,
                    BurgerOrderType = (BurgerOrderType)o.OrderType,
                    AirDistance = OrderManager.GetAirDistance(o),
                    ActualDistance = OrderManager.CalculateActualDistance(o), /// כאן צריך להשתמש ב Google map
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
        internal static double? CalculateActualDistance(DO.Order order)
        {
            // 1. שליפת מיקום החברה מהקונפיגורציה
            double? shopLat = s_dal.Config.Latitude;
            double? shopLon = s_dal.Config.Longtitude ; 

            // 2. בדיקות תקינות (אם חסר מיקום חברה או מיקום הזמנה - אי אפשר לחשב)
            if (shopLat == null || shopLon == null || order.Latitude == 0 || order.Longitude == 0)
            {
                return null;
            }

            // 3. קריאה לכלי שלנו
            return Tools.GetActualDistance(shopLat.Value, shopLon.Value, order.Latitude, order.Longitude, (BO.TransportType)order.OrderType );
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
        var elapsed = s_dal.Config.Clock - o.OrderTimeStart;
        var maxTime = s_dal.Config.MaxTimeSupllyRange;
        var riskRange = s_dal.Config.RiskRange;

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

                if (!deliveries.Any())
                    return BO.OrderStatus.Open;

                // choose the most recent delivery (prefer DeliveryEndTime, fallback to DeliveryStartTime)
                var last = deliveries
                    .OrderBy(d => d.DeliveryEndTime ?? d.DeliveryStartTime)
                    .Last();

                // still in progress if final state not set
                if (last.DeliveryFinalState == null)
                    return BO.OrderStatus.InProgress;

                // map final delivery state to order status
                var final = (BO.DeliveryFinalStatus)last.DeliveryFinalState!;
                return final switch
                {
                    BO.DeliveryFinalStatus.Delivered => BO.OrderStatus.Delivered,
                    BO.DeliveryFinalStatus.CustomerRefused => BO.OrderStatus.CustomerRefused,
                    BO.DeliveryFinalStatus.Canceled => BO.OrderStatus.Cancelled,
                    _ => BO.OrderStatus.Open
                };
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlDoesNotExistException("Order or delivery not found", ex);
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

    }
}
