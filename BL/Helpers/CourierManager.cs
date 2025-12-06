using BO;
using DalApi;
namespace BL;

internal static class CourierManager
{
    // גישה לשכבת הנתונים
    private static readonly IDal s_dal = DalApi.Factory.Get;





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
    }
    internal static string Login(int id, string? password = null)
    {
        try
        {
            if (id == s_dal.Config.bossId && password == s_dal.Config.bossPassword)
                return "Manager";

            var courier = s_dal.Courier.Read(id);
            if (courier == null)
                throw new BlDoesNotExistException("Courier not found");

            if (!string.IsNullOrEmpty(password) && courier.Password != password)
                throw new BlInvalidActionException("Wrong password");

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

}