
namespace BO;
using BO.Helpers;
/// <summary>
/// ישות נתונים לוגית "משלוח סגור ברשימה"
/// (מיועדת להצגת היסטוריית משלוחים של שליח ספציפי)
/// </summary>
public class ClosedDeliveryInList
{
    /// <summary>
    /// מספר מזהה רץ של ישות המשלוח (מתוך DO.Delivery)
    /// (לא יופיע בתצוגה, אך נדרש לזיהוי)
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// מספר מזהה רץ של ישות ההזמנה (מתוך DO.Delivery -> OrderId)
    /// </summary>
    public int OrderId { get; init; }

    public BurgerOrderType BurgerOrderType { get; init; }

    /// <summary>
    /// כתובת מלאה של ההזמנה (מתוך DO.Order)
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// סוג השילוח שבוצע בפועל (מתוך DO.Delivery)
    /// </summary>
    public TransportType DeliveryTransportType { get; init; }

    /// <summary>
    /// מרחק בפועל (מתוך DO.Delivery)
    /// (יכול להיות null אם לא הוזן)
    /// </summary>
    public double? ActualDistance { get; init; }

    /// <summary>
    /// סך זמן השלמת הטיפול
    /// (מחושב ב-BL: הפרש בין זמן תחילת משלוח לזמן סיום משלוח)
    /// </summary>
    public TimeSpan ProcessingTime { get; init; }

    /// <summary>
    /// סוג סיום המשלוח (סטטוס סופי: סופק/בוטל/סירב)
    /// (מתוך DO.Delivery)
    /// </summary>
    public DeliveryFinalStatus? Status { get; init; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר Tools
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}