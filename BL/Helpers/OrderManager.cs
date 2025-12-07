using BO;
using DalApi;

namespace Helpers
{
    internal static class OrderManager
    {
        private static IDal s_dal = Factory.Get; //stage 4
        internal static ObserverManager Observers = new(); //stage 5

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
                    BO.DeliveryFinalStatus.Canceled => BO.OrderStatus.Canceled,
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
