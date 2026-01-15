
namespace BO;
using Helpers;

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
    public int DeliveryId { get; set; }

    /// <summary>
    /// תעודת זהות של השליח
    /// (יכול להיות null)
    /// </summary>
    public int? CourierId { get; set; }

    /// <summary>
    /// שם השליח
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public string? CourierName { get; set; }

    /// <summary>
    /// סוג השילוח (אופנוע/רכב וכו')
    /// (לקוח מ-DO.Delivery)
    /// </summary>
    public TransportType TransportType { get; set; }

    /// <summary>
    /// זמן תחילת משלוח (איסוף)
    /// (לקוח מ-DO.Delivery)
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// סוג סיום משלוח (סטטוס סופי: סופק/בוטל/וכו')
    /// (יכול להיות null אם המשלוח עדיין לא הסתיים)
    /// </summary>
    public OrderStatus? Status { get; set; }

    /// <summary>
    /// זמן סיום משלוח
    /// (יכול להיות null אם המשלוח עדיין לא הסתיים)
    /// </summary>
    public DateTime? EndTime { get; set; }


    public TimeSpan? ProcessingTime { get; set; }
    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}