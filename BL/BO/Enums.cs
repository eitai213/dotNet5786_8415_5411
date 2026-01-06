
namespace BO;

/// <summary>
/// סטטוס הזמנה (מחושב בשכבה הלוגית על סמך מצב המשלוח האחרון)
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// פתוחה - לא נמצאת בטיפול של אף שליח כרגע ועוד לא נסגרה מסיבה כלשהי
    /// </summary>
    Open,

    /// <summary>
    /// בטיפול - בטיפול כרגע על ידי שליח (שויכה לשליח או נאספה)
    /// </summary>
    InProgress,

    /// <summary>
    /// סופקה - ההזמנה סגורה, נמסרה למזמין (סוג סיום המשלוח האחרון: "סופק")
    /// </summary>
    Delivered,

    /// <summary>
    /// מזמין סירב לקבל - ההזמנה סגורה (סוג סיום המשלוח האחרון: "מזמין סירב לקבל")
    /// </summary>
    CustomerRefused,

    /// <summary>
    /// בוטלה - ההזמנה סגורה (סוג סיום המשלוח האחרון: "בוטל")
    /// </summary>
    Cancelled,
    /// <summary>
    /// בשביל הסינון במסכי ה  PL
    /// </summary>
    All
}


/// <summary>
/// סטטוס עמידה בזמנים של ההזמנה
/// (מחושב בשכבה הלוגית לפי זמני המשלוח והגדרות התצורה)
/// </summary>
public enum ScheduleStatus
{
    /// <summary>
    /// סטטוס לא מוגדר / התחלתי
    /// </summary>
    None,

    /// <summary>
    /// בזמן (OnTime)
    /// ההזמנה סגורה וסופקה בזמן, או שהיא פתוחה ויש עוד מספיק זמן לספק אותה (מעל טווח הסיכון)
    /// </summary>
    OnTime,

    /// <summary>
    /// בסיכון (InRisk)
    /// ההזמנה פתוחה והזמן שנותר לאספקה קטן מטווח הסיכון המוגדר, אך טרם עבר זמן האספקה המירבי
    /// </summary>
    InRisk,

    /// <summary>
    /// באיחור (Late)
    /// ההזמנה סגורה וסופקה לאחר הזמן, או שהיא פתוחה וכבר עבר זמן האספקה המירבי
    /// </summary>
    Late
}

public enum TransportType
{
    Foot = 0,
    Bicycle = 1,
    Motorcycle = 2,
    Car = 3,
    All=4,
}

public enum BurgerOrderType
{
    NotChosen = 0,Fries = 1, singlePatty = 2, doublePatty = 3,
}

/// <summary>
/// סטטוס סיום משלוח (מייצג כיצד הסתיים המשלוח)
/// </summary>
public enum DeliveryFinalStatus
{
    Delivered,          // סופק בהצלחה
    CustomerRefused,    // הלקוח סירב לקבל
    Canceled            // המשלוח בוטל
}

 
public enum CourierSortField
{
    byId = 0 , byName = 1 , byDistanceFromTheResturant = 2 , All = 3
}


public enum TimeUnit { MINUTE, HOUR, DAY, YEAR }
