using DO;

namespace BO;

/// <summary>
/// ישות לוגית המייצגת הזמנה שנמצאת כרגע בטיפול שליח.
/// מכילה פרטים רלוונטיים למעקב וצפייה בלבד.
/// </summary>
public class OrderInProgress
{
    /// <summary>
    /// מספר מזהה של ישות המשלוח (DeliveryId מתוך DO.Delivery)
    /// לא יופיע בתצוגה למשתמש, אבל נדרש לזיהוי פנימי
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// מספר מזהה של ישות ההזמנה (OrderId מתוך DO.Order)
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// סוג ההזמנה / כלי הרכב הנדרש
    /// </summary>
    public TransportType TransportType { get; init; }

    /// <summary>
    /// תיאור מילולי של ההזמנה (יכול להיות null)
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// כתובת מלאה של יעד ההזמנה
    /// </summary>
    public string DeliveryAddress { get; init; }

    /// <summary>
    /// מרחק אווירי מהחברה ליעד (מחושב מתמטית)
    /// </summary>
    public double AirDistance { get; init; }

    /// <summary>
    /// מרחק בפועל (אם ידוע, אחרת null)
    /// </summary>
    public double? ActualDistance { get; init; }

    /// <summary>
    /// שם מלא של המזמין
    /// </summary>
    public string CustomerName { get; init; }

    /// <summary>
    /// טלפון של המזמין
    /// </summary>
    public string CustomerPhone { get; init; }

    /// <summary>
    /// זמן פתיחת ההזמנה
    /// </summary>
    public DateTime OrderCreationTime { get; init; }

    /// <summary>
    /// זמן תחילת משלוח (איסוף)
    /// </summary>
    public DateTime? PickUpTime { get; init; }

    /// <summary>
    /// זמן אספקה צפוי (מחושב לפי תחילת משלוח + זמן משוער)
    /// </summary>
    public DateTime? ExpectedSupplyTime { get; init; }

    /// <summary>
    /// זמן אספקה מירבי שהובטח ללקוח
    /// </summary>
    public DateTime MaxSupplyTime { get; init; }

    /// <summary>
    /// סטטוס ההזמנה (בטיפול, נאסף, סופק וכו')
    /// </summary>
    public OrderStatus Status { get; init; }

    /// <summary>
    /// סטטוס עמידה בזמנים (בזמן, באיחור etc.)
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// סך זמן שנותר לסיום ההזמנה (הפרש בין זמן האספקה המירבי לעכשיו)
    /// </summary>
    public TimeSpan TimeRemaining { get; init; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר
    /// </summary>
   // public override string ToString() => this.ToStringProperty();
}