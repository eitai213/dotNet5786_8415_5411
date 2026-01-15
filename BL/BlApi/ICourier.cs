using BO;

namespace BlApi;

/// <summary>
/// ממשק שירות לוגי עבור ישות "שליח"
/// כולל את כל הפעולות שמותר לבצע על שליחים במערכת.
/// </summary>
public interface ICourier : IObservable //stage 5 הרחבת ממשק
{
    /// <summary>
    /// מתודת כניסה למערכת.
    /// מקבלת ת"ז (ושם משתמש/סיסמה בתוספת במידה ומומש),
    /// ומחזירה את סוג המשתמש (מנהל או שליח).
    /// </summary>
    /// <param name="id">ת"ז של המשתמש המבקש להתחבר.</param>
    /// <param name="password">סיסמה (אם נעשה שימוש בתוספת זו).</param>
    /// <returns>סוג המשתמש – לדוגמה "מנהל" או "שליח".</returns>
    string Login(int id, string? password = null);

    /// <summary>
    /// מחזירה רשימת שליחים בהתאם לסינון ולמיון המבוקשים.
    /// בשימוש במסך "ניהול שליחים".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (חייב להיות מנהל).</param>
    /// <param name="isActiveFilter">אם null – לא מבוצע סינון. אם true – רק פעילים, אם false – רק לא פעילים.</param>
    /// <param name="sortBy">פרמטר מיון – יכול להיות null (ללא מיון) או לפי תכונה נבחרת (למשל לפי שם, לפי סוג שילוח וכו').</param>
    /// <returns>אוסף של ישויות לוגיות מסוג BO.CourierInList.</returns>
    IEnumerable<BO.CourierInList> GetCouriers(int requesterId, bool? isActiveFilter = null, BO.CourierSortField? sortBy = null);

    /// <summary>
    /// מחזירה את פרטי השליח הספציפי.
    /// בשימוש במסך "שליח ראשי" או "ניהול שליח בודד".
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש.</param>
    /// <param name="courierId">ת"ז של השליח שמבקשים עליו מידע.</param>
    /// <returns>אובייקט BO.Courier עם כל הפרטים של השליח המבוקש.</returns>
    BO.Courier GetCourier(int requesterId, int courierId);

    /// <summary>
    /// מעדכנת את פרטי השליח הקיים במערכת.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (שליח עצמו או מנהל).</param>
    /// <param name="courier">אובייקט קיים עם כל הפרטים המעודכנים של השליח.</param>
    void UpdateCourier(int requesterId, BO.Courier courier);

    /// <summary>
    /// מוסיפה שליח חדש למערכת.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (חייב להיות מנהל).</param>
    /// <param name="courier">אובייקט חדש מטיפוס BO.Courier להוספה.</param>
    void AddCourier(int requesterId, BO.Courier courier);

    /// <summary>
    /// מוחקת שליח קיים מהמערכת.
    /// ניתן למחוק שליח רק אם לא טיפל מעולם בהזמנות או אינו מטפל כרגע.
    /// </summary>
    /// <param name="requesterId">ת"ז של המשתמש המבקש (חייב להיות מנהל).</param>
    /// <param name="courierId">ת"ז של השליח למחיקה.</param>
    void DeleteCourier(int requesterId, int courierId);

    /// <summary>
    /// ממיין את הרשימה של הCourier לפי sortField
    /// <param name="couriers"> הרשימה שצריך למיין </param>
    /// <param name="sortField">הקריטריון למיון הרשימה</param>
    /// <param name="descending">עולה או יורד</param>
    /// <returns></returns>
    public IEnumerable<CourierInList> SortCouriers(IEnumerable<CourierInList> couriers,CourierSortField sortField, bool descending = false);


    /// <summary>
    /// מתודה לשינוי סיסמה
    /// </summary>
    /// <param name="courierId">התז של השליח</param>
    /// <param name="oldPassword">סיסמה ישנה של השליח</param>
    /// <param name="newPassword">סיסמה חדשה של השליח</param>
    void ChangePassword(int courierId, string oldPassword, string newPassword);

}



