
namespace BO;
using BO.Helpers;

/// <summary>
/// ישות נתונים לוגית "משלוח ברשימה"
/// (משמשת להצגת היסטוריית משלוחים בתוך ישות "הזמנה")
/// </summary>
public class DeliveryPerOrderInList
{
    /// <summary>
    /// מספר מזהה רץ של ישות המשלוח
    /// (לא יופיע בתצוגה, אך נדרש לזיהוי)
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// תעודת זהות של השליח
    /// (יכול להיות null)
    /// </summary>
    public int? CourierId { get; init; }

    /// <summary>
    /// שם השליח
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public string CourierName { get; init; }

    /// <summary>
    /// סוג השילוח (אופנוע/רכב וכו')
    /// (לקוח מ-DO.Delivery)
    /// </summary>
    public TransportType TransportType { get; init; }

    /// <summary>
    /// זמן תחילת משלוח (איסוף)
    /// (לקוח מ-DO.Delivery)
    /// </summary>
    public DateTime StartTime { get; init; }

    /// <summary>
    /// סוג סיום משלוח (סטטוס סופי: סופק/בוטל/וכו')
    /// (יכול להיות null אם המשלוח עדיין לא הסתיים)
    /// </summary>
    public DeliveryFinalStatus? Status { get; init; }

    /// <summary>
    /// זמן סיום משלוח
    /// (יכול להיות null אם המשלוח עדיין לא הסתיים)
    /// </summary>
    public DateTime? EndTime { get; init; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}