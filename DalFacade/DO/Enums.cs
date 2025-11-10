

namespace DO;
public enum Year
{
    FirstYear,
    SecondYear,
    ThirdYear,
    ExtraYear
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
    Open=0, Close=1, BeingHandlend=2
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