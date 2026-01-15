
namespace BO;
using Helpers;

/// <summary>
/// ישות נתונים לוגית "שליח ברשימה"
/// מכילה פרטים עבור ישות נתונים לוגית "שליח ברשימה"
/// ישות שהיא לצפייה בלבד (למשל עבור מסך "ניהול שליחים" למנהל)
/// </summary>
public class CourierInList
{
    /// <summary>
    /// ת"ז שליח
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// שם מלא (פרטי ומשפחה)
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// האם השליח פעיל
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public bool IsActive { get; init; }

    //מייל של השליח
    public string Email { get; set; } = "";
    /// <summary>
    /// טלפון של השליח
    /// </summary>
    public string PhoneNumber { get; set; } = "";


    /// <summary>
    /// מרחק מקסימלי עבורו השליח עושה משלוחים
    /// </summary>
    public double? MaxDistance { get; set; } = 67;


    /// <summary>
    /// סוג השילוח (כלי רכב)
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public TransportType TransportType { get; init; }

    /// <summary>
    /// זמן תחילת עבודה בחברה
    /// (לקוח מ-DO.Courier)
    /// </summary>
    public DateTime StartTime { get; init; }

    // --- שדות מחושבים ע"י השכבה הלוגית ---

    /// <summary>
    /// סך ההזמנות שסיפק בזמן
    /// (מחושב ב-BL: סך המשלוחים שבוצעו ע"י השליח עם זמן סיום קטן/שווה לזמן אספקה מירבי)
    /// </summary>
    public int TotalOnTimeOrders { get; init; }

    /// <summary>
    /// סך ההזמנות שסיפק באיחור
    /// (מחושב ב-BL: סך המשלוחים שבוצעו ע"י השליח עם זמן סיום גדול מזמן אספקה מירבי)
    /// </summary>
    public int TotalLateOrders { get; init; }

    /// <summary>
    /// מספר מזהה של ההזמנה בטיפול (במידה וקיימת)
    /// אם אין הזמנה בטיפול כרגע - הערך הוא null
    /// </summary>
    public int? CurrentOrderId { get; init; }


    /// <summary>
    /// משכורת של השליח
    /// </summary>
    public double Salary { get; set; }

    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר Tools
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}