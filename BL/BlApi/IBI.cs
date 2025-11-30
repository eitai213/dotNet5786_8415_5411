using DalApi;

namespace BlApi;

public interface IBl
{
    IAdmin Admin { get; }
    ICourier Courier { get; }
    IOrder Order { get; }
    IDelivery Delivery { get; }
    // הוסף כאן ישויות נוספות
}
