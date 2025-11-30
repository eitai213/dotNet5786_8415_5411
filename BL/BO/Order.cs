namespace BO;
using Helpers;

public class Order
{
    /// <summary>
    /// מספר מזהה רץ של ישות ההזמנה מתוך DO.Order)
    /// </summary>
    public int Id { get; init; }

  
    public BurgerOrderType BurgerOrderType { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// כתובת מלאה של ההזמנה (מחושבת/נלקחת מ-DO.Order)
    /// </summary>
    public string DeliveryAddress { get; set; }

    // --- שדות מיקום (לא לתצוגה, משמשים לחישובים) ---
    /// <summary>
    /// קו רוחב (Latitude) - מתעדכן אוטומטית בעקבות עדכון כתובת
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// קו אורך (Longitude) - מתעדכן אוטומטית בעקבות עדכון כתובת
    /// </summary>
    public double Longitude { get; set; }
    // -------------------------------------------------

    /// <summary>
    /// מרחק אווירי מהחברה ליעד (מחושב ב-BL)
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// שם מלא של המזמין
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// טלפון של המזמין
    /// </summary>
    public string CustomerPhone { get; set; }


    public int WeightOfDelivery { get; set; }

    /// <summary>
    /// זמן פתיחת ההזמנה
    /// </summary>
    public DateTime OrderCreationTime { get; init; }

    /// <summary>
    /// זמן אספקה צפוי (מחושב ב-BL אם קיים משלוח נוכחי)
    /// יכול להיות null אם טרם שויך שליח
    /// </summary>
    public DateTime? ExpectedSupplyTime { get; set; }

    /// <summary>
    /// זמן אספקה מירבי שהובטח ללקוח (מחושב ב-BL)
    /// </summary>
    public DateTime MaxSupplyTime { get; set; }

    /// <summary>
    /// סטטוס ההזמנה (מחושב ב-BL)
    /// </summary>
    public OrderStatus CurrentStatus { get; set; }

    /// <summary>
    /// סטטוס עמידה בזמנים (מחושב ב-BL)
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; set; }

    /// <summary>
    /// סך זמן שנותר לסיום ההזמנה (או זמן שחלף אם בפיגור)
    /// </summary>
    public TimeSpan TimeRemaining { get; set; }

    /// <summary>
    /// רשימת משלוחים עבור ההזמנה (היסטוריה + נוכחי)
    /// יכולה להיות null אם אין אף משלוח עדיין
    /// </summary>
    public List<DeliveryPerOrderInList>? Deliveries { get; set; }

    /// <summary>
    /// דריסה של ToString להצגת כל שדות ההזמנה
    /// </summary>
    public override string ToString()
    {
        return $"Order Id: {Id}, " +
               $"BurgerOrderType: {BurgerOrderType}, " +
               $"Description: {Description}, " +
               $"DeliveryAddress: {DeliveryAddress}, " +
               $"Latitude: {Latitude}, " +
               $"Longitude: {Longitude}, " +
               $"AirDistance: {AirDistance}, " +
               $"CustomerName: {CustomerName}, " +
               $"CustomerPhone: {CustomerPhone}, " +
               $"WeightOfDelivery: {WeightOfDelivery}, " +
               $"OrderCreationTime: {OrderCreationTime}, " +
               $"ExpectedSupplyTime: {ExpectedSupplyTime}, " +
               $"MaxSupplyTime: {MaxSupplyTime}, " +
               $"CurrentStatus: {CurrentStatus}, " +
               $"ScheduleStatus: {ScheduleStatus}, " +
               $"TimeRemaining: {TimeRemaining}, " +
               $"Deliveries: {(Deliveries == null ? "null" : string.Join(", ", Deliveries))}";
    }
}