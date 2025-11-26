namespace Dal;
using DalApi;


sealed internal class DalList : IDal
{
    public static IDal Instance { get; } = new DalList();
    private DalList() { }
    public ICourier Courier => new CourierImplementation();

    public IOrder Order => new OrderImplementation();

    public IDelivery Delivery => new DeliveryImplementation();

    public IConfig Config => new ConfigImplementation();

    public void ResetDB()
    {
        Courier.DeleteAll();
        Order.DeleteAll();
        Delivery.DeleteAll();
        Config.Reset();



    }
}