

namespace DO;


public enum TransportType
{
    Foot = 0,
    Bicycle = 1,
    Motorcycle = 2,
    Car = 3,
    All = 4,
}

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
    Cancelled
}


public enum BurgerOrderType
{
    Fries=0,singlePatty=1,doublePatty=2,
}

public enum MainOptions
{
    Exit = 0 , Coureir =1 ,Order =2 , Delivery = 3,
    DoInitialization = 4 , ShowDataSource = 5,
    Config = 6 , ResetAll = 7 
}


