using BO;
using System.Text.Json;

namespace BlApi;

/// <summary>
/// ממשק שירות לוגי עבור ישות "הזמנה"
/// כולל את כל הפעולות הקשורות להזמנות ומשלוחים.
/// </summary>
public interface IOrder : IObservable //stage 5 הרחבת ממשק
{
    /// <summary>
    /// מחזירה סיכום כמויות של הזמנות לפי סוגי סטטוסים שונים.
    /// בשימוש במסך "ניהול ראשי".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (מנהל בלבד).</param>
    /// <returns>מערך כמויות לפי סטטוסים (שילוב של סטטוס הזמנה וסטטוס עמידה בזמנים).</returns>
    int[] GetOrderStatistics(int requesterId);

    /// <summary>
    /// מחזירה רשימת הזמנות בהתאם לסינון ולמיון המבוקשים.
    /// בשימוש במסך "ניהול הזמנות".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (מנהל בלבד).</param>
    /// <param name="filterBy">שדה לסינון (nullable).</param>
    /// <param name="filterValue">ערך לסינון (nullable).</param>
    /// <param name="sortBy">שדה למיון (nullable).</param>
    /// <returns> זה מה ההזמנה מכילהBurgerOrderType.</returns>
    IEnumerable<BO.OrderInList> GetOrders(int requesterId, BO.OrderStatus? filterBy = null, object? filterValue = null, BO.OrderStatus? sortBy = null);

    /// <summary>
    /// מחזירה פרטים מלאים של הזמנה מסוימת.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="orderId">מזהה ההזמנה המבוקשת.</param>
    /// <returns>אובייקט BO.Order עם כל פרטי ההזמנה והמשלוחים שלה.</returns>
    BO.Order GetOrder(int requesterId, int orderId);

    /// <summary>
    /// מעדכנת פרטי הזמנה קיימת (עבור מנהל).
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="order">אובייקט קיים לעדכון מטיפוס BO.Order.</param>
    void UpdateOrder(int requesterId, BO.Order order);

    /// <summary>
    /// מוסיפה הזמנה חדשה למערכת.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (מנהל בלבד).</param>
    /// <param name="order">אובייקט חדש להוספה מטיפוס BO.Order.</param>
    void AddOrder(int requesterId, BO.Order order);

    /// <summary>
    /// מבטלת הזמנה (על ידי מנהל או שליח בהתאם לסטטוס).
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="orderId">מזהה ההזמנה לביטול.</param>
    void CancelOrder(int requesterId, int orderId);

    /// <summary>
    /// שליח מסיים טיפול בהזמנה – מעדכן את סוג הסיום לזמן הנוכחי.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש (חייב להיות השליח המבצע).</param>
    /// <param name="courierId">ת"ז של השליח המסיים את ההזמנה.</param>
    /// <param name="deliveryId">מזהה המשלוח שעליו מדווחים על סיום טיפול.</param>
    void CompleteOrder(int requesterId, int courierId, int deliveryId, OrderStatus FinalStatusForOrder);

    /// <summary>
    /// שליח בוחר הזמנה לטיפול (הזמנה פתוחה בלבד).
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="courierId">ת"ז של השליח שבוחר לטפל.</param>
    /// <param name="orderId">מזהה ההזמנה הנבחרת.</param>
    void AssignOrderToCourier(int requesterId, int courierId, int orderId);

    /// <summary>
    /// מחזירה רשימת הזמנות סגורות של שליח מסוים.
    /// בשימוש במסך "היסטוריית משלוחים של שליח".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="courierId">ת"ז של השליח שעבורו רוצים את ההיסטוריה.</param>
    /// <param name="filterBy">סינון לפי סוג הזמנה (nullable).</param>
    /// <param name="sortBy">מיון לפי שדה נבחר (nullable).</param>
    /// <returns>אוסף ממוין של BO.ClosedDeliveryInList.</returns>
    IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveries(int requesterId, int courierId, BO.OrderStatus? filterBy = null, BO.OrderStatus? sortBy = null);

    /// <summary>
    /// מחזירה רשימת הזמנות פתוחות המתאימות לשליח מסוים לבחירה.
    /// בשימוש במסך "בחירת הזמנה לטיפול".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (שליח).</param>
    /// <param name="courierId">ת"ז של השליח שעבורו מחזירים את ההזמנות.</param>
    /// <param name="filterBy">סינון לפי סוג הזמנה (nullable).</param>
    /// <param name="sortBy">מיון לפי שדה נבחר (nullable).</param>
    /// <returns>אוסף של BO.OpenOrderInList – הזמנות פתוחות רלוונטיות לשליח.</returns>
    IEnumerable<BO.OpenOrderInList> GetOpenOrders(int requesterId, int courierId, BO.OrderStatus? filterBy = null, BO.OrderStatus? sortBy = null);

    /// <summary>
    /// מחזירה קואורדינטות גיאוגרפיות מתוך כתובת.
    /// </summary>
    /// <param name="address">כתובת מלאה.</param>
    /// <returns>קואורדינטות (רוחב, אורך) או null אם לא נמצא.</returns>
    (double lat, double lon)? GetCoordinatesFromAddress(string address);
   
    //Task<(double? lat, double? lon)> GetCoordinatesAsync(string address);


}
