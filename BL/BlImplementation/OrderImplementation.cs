using BL;
using BlApi;
using BO;
using DalApi;
using Helpers;
using System.Text.Json;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace BlImplementation;

/// <summary>
/// מימוש לוגי של פעולות על הזמנות.
/// כולל ניהול משלוחים, חישוב עמידה בזמנים, ובקרה על סטטוסים.
/// </summary>
internal class OrderImplementation : BlApi.IOrder
{
    private readonly IDal s_dal = DalApi.Factory.Get;

    public int[] GetOrderStatistics(int requesterId)
        => OrderManager.GetOrderStatistics(requesterId);

    public IEnumerable<OrderInList> GetOrders(int requesterId, OrderStatus? filterBy = null, object? filterValue = null, OrderStatus? sortBy = null)
        => OrderManager.GetOrders(requesterId, filterBy, sortBy);

    public Order GetOrder(int requesterId, int orderId)
        => OrderManager.GetOrder(requesterId, orderId);

    public async Task UpdateOrder(int requesterId, Order order)
        => await OrderManager.UpdateOrder(requesterId, order).ConfigureAwait(false);

    public async Task AddOrder(int requesterId, Order order)
        => await OrderManager.AddOrder(requesterId, order).ConfigureAwait(false);

    public void CancelOrder(int requesterId, int orderId)
        => OrderManager.CancelOrder(requesterId, orderId);

    public async Task AssignOrderToCourier(int requesterId, int courierId, int orderId)
        => await OrderManager.AssignOrderToCourierAsync(requesterId, courierId, orderId).ConfigureAwait(false);

    public void CompleteOrder(int requesterId, int courierId, int deliveryId, OrderStatus FinalOrderStatusSelected)
        => OrderManager.CompleteOrder(requesterId, courierId, deliveryId, FinalOrderStatusSelected);

    public async Task<IEnumerable<ClosedDeliveryInList>> GetClosedDeliveries(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        => await OrderManager.GetClosedDeliveriesAsync(requesterId, courierId, filterBy, sortBy).ConfigureAwait(false);

    public async Task<IEnumerable<OpenOrderInList>> GetOpenOrders(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
        => await OrderManager.GetOpenOrdersAsync(requesterId, courierId, filterBy, sortBy).ConfigureAwait(false);

    public Task<(double lat, double lon)?> GetCoordinatesFromAddressAsync(string address)
        => OrderManager.GetCoordinatesFromAddressAsync(address);

    public void AddObserver(Action listObserver)
    {
        Debug.WriteLine($"[OrderImplementation] AddObserver called. BL hash={BlApi.Factory.Get?.GetHashCode()}, OrderManager.Observers hash={OrderManager.Observers.GetHashCode()}, observer={listObserver.Method.DeclaringType?.FullName}.{listObserver.Method.Name} (Thread {Thread.CurrentThread.ManagedThreadId})");
        OrderManager.Observers.AddListObserver(listObserver); //stage 5
    }

    public void AddObserver(int id, Action observer)
    {
        Debug.WriteLine($"[OrderImplementation] AddObserver(id={id}) called. BL hash={BlApi.Factory.Get?.GetHashCode()}, OrderManager.Observers hash={OrderManager.Observers.GetHashCode()}, observer={observer.Method.DeclaringType?.FullName}.{observer.Method.Name} (Thread {Thread.CurrentThread.ManagedThreadId})");
        OrderManager.Observers.AddObserver(id, observer); //stage 5
    }

    public void RemoveObserver(Action listObserver)
    {
        Debug.WriteLine($"[OrderImplementation] RemoveObserver called. BL hash={BlApi.Factory.Get?.GetHashCode()}, OrderManager.Observers hash={OrderManager.Observers.GetHashCode()}, observer={listObserver.Method.DeclaringType?.FullName}.{listObserver.Method.Name} (Thread {Thread.CurrentThread.ManagedThreadId})");
        OrderManager.Observers.RemoveListObserver(listObserver); //stage 5
    }

    public void RemoveObserver(int id, Action observer)
    {
        Debug.WriteLine($"[OrderImplementation] RemoveObserver(id={id}) called. BL hash={BlApi.Factory.Get?.GetHashCode()}, OrderManager.Observers hash={OrderManager.Observers.GetHashCode()}, observer={observer.Method.DeclaringType?.FullName}.{observer.Method.Name} (Thread {Thread.CurrentThread.ManagedThreadId})");
        OrderManager.Observers.RemoveObserver(id, observer); //stage 5
    }
}
