
namespace BO;
using Helpers;

/// <summary>
/// ישות נתונים לוגית "הזמנה פתוחה ברשימה"
/// (מיועדת למסך בחירת הזמנה לטיפול על ידי שליח ספציפי)
/// </summary>
public class OpenOrderInList
{
    /// <summary>
    /// ת"ז שליח (עבורו מחושבת הרשימה)
    /// (לא יופיע בתצוגה, אך נדרש ללוגיקה פנימית)
    /// </summary>
    public int? CourierId { get; init; }

    /// <summary>
    /// מספר מזהה רץ של ההזמנה (מתוך DO.Order)
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// סוג ההזמנה / משקל וכדומה (מתוך DO.Order)
    /// </summary>
    public BurgerOrderType BurgerOrderType { get; init; }

    public int  WeightOfDelivery { get; init; }

    /// <summary>
    /// כתובת מלאה של ההזמנה (מתוך DO.Order)
    /// </summary>
    public string DeliveryAddress { get; init; }

    /// <summary>
    /// מרחק אווירי מהחברה ליעד (מחושב מתמטית)
    /// </summary>
    public double AirDistance { get; init; }

    /// <summary>
    /// מרחק בפועל ממיקום השליח הנוכחי ליעד
    /// (מחושב ב-BL ספציפית לשליח הצופה. אם לא חושב - null)
    /// </summary>
    public double? ActualDistance { get; init; }

    /// <summary>
    /// הערכת זמן בפועל (על בסיס מהירות וכבישים)
    /// (אם לא חושב - null)
    /// </summary>
    public TimeSpan? EstimatedTime { get; init; }

    /// <summary>
    /// סטטוס עמידה בזמנים (מחושב ב-BL)
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// סך זמן שנותר לסיום ההזמנה (עד זמן האספקה המירבי)
    /// </summary>
    public TimeSpan TimeRemaining { get; init; }

    /// <summary>
    /// זמן אספקה מירבי (מחושב ב-BL על בסיס זמן יצירה + תצורה)
    /// </summary>
    public DateTime MaxSupplyTime { get; init; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר Tools
    /// </summary>

    public string? CustomerName { get; init; } // עבור עמודת Customer
    public BO.OrderStatus Status { get; init; } // עבור עמודת Status

    public override string ToString() => this.ToStringProperty();
}