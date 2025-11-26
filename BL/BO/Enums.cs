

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
    Canceled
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
    Car = 3
}

public enum OrderState
{
    Open = 0, Close = 1, BeingHandlend = 2
}

public enum BurgerOrderType
{
    Fries = 0, singlePatty = 1, doublePatty = 2,
}

public enum MainOptions
{
    Exit = 0, Coureir = 1, Order = 2, Delivery = 3,
    DoInitialization = 4, ShowDataSource = 5,
    Config = 6, ResetAll = 7
}

public enum DeliveryType
{
    City = 0,
    Intercity = 1,
    Express = 2
}

public enum FinalDeliveryState
{
    Open = 0,
    Close = 1,
    BeingHandlend = 2   // שומר את האיות כמו אצלך כדי להיות עקבי
}