
namespace BO;
using Helpers;

public class Courier
{
    /// <summary>
    /// תעודת זהות של השליח (מזהה ייחודי)
    /// לא ניתן לשינוי לאחר יצירה
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// שם מלא של השליח
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// כתובת אימייל
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// מספר טלפו
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// סיסמה לכניסה למערכת (עבור השליח
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// האם השליח פעיל
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// מרחק מקסימלי שהשליח מוכן לבצע בו משלוחים
    /// </summary>
    public double? MaxDistance { get; set; }

    /// <summary>
    /// סוג כלי הרכב של השליח
    /// </summary>
    public TransportType TransportType { get; set; }

    /// <summary>
    /// תאריך תחילת עבודה
    /// </summary>
    public DateTime StartTime { get; set; }


    /// <summary>
    /// סך ההזמנות שסופקו בזמן
    /// </summary>
    public int TotalOnTimeOrders { get; set; }

    /// <summary>
    /// סך ההזמנות שסופקו באיחור
    /// </summary>
    public int TotalLateOrders { get; set; }

    /// <summary>
    /// פרטי ההזמנה שנמצאת כרגע בטיפול אם יש הזמנה 
    /// יכול להיות null אם השליח פנוי
    /// </summary>
    public OrderInProgress? CurrentOrder { get; set; }


    /// <summary>
    /// משכורת של השליח
    /// </summary>
    public double Salary { get; set; }


    /// <summary>
    /// דריסה של ToString באמצעות מתודת העזר
    /// </summary>
    public override string ToString() => this.ToStringProperty();
}