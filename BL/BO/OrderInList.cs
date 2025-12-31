
namespace BO;
using Helpers;
/// <summary>
/// ישות נתונים לוגית "הזמנה ברשימה"
/// מכילה פרטים עבור ישות נתונים לוגית "הזמנה ברשימה"
/// ישות שהיא לצפייה בלבד (מופיעה ברשימות במסכי ניהול)
/// </summary>
public class OrderInList
{

    public string? CustomerName { get; set; }

    /// <summary>
    /// מספר מזהה רץ של ישות המשלוח (מתוך DO.Delivery)
    /// אם עדיין לא נעשה משלוח - יהיה null
    /// </summary>
    public int? DeliveryId { get; init; }

    /// <summary>
    /// מספר מזהה רץ של ישות ההזמנה (מתוך DO.Order)
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// סוג ההזמנה (מתוך DO.Order)
    /// </summary>
    public BurgerOrderType BurgerOrderType { get; init; }

    /// <summary>
    /// מרחק אווירי (מחושב ב-BL: מרחק מהחברה לכתובת ההזמנה)
    /// </summary>
    public double AirDistance { get; init; }

    /// <summary>
    /// סטטוס ההזמנה (מחושב ב-BL על סמך מצב המשלוח האחרון)
    /// </summary>
    public OrderStatus Status { get; init; }

    /// <summary>
    /// סטטוס עמידה בזמנים (מחושב ב-BL)
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// סך זמן שנותר לסיום ההזמנה
    /// (אם סגורה - 0, אחרת ההפרש בין דד-ליין לעכשיו)
    /// </summary>
    public TimeSpan TimeRemaining { get; init; }

    /// <summary>
    /// סך זמן השלמת הטיפול
    /// (אם פתוחה - 0, אחרת ההפרש בין זמן פתיחה לזמן סיום משלוח אחרון)
    /// </summary>
    public TimeSpan ProcessingTime { get; init; }

    /// <summary>
    /// סך משלוחים שבוצעו עבור ההזמנה (כולל נוכחי וקודמים)
    /// </summary>
    public int AmountOfDeliveries { get; init; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר Tools
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}