using BL;
using BlApi;
using BO;
using DalApi;
using Helpers;
using System.Text.Json;

namespace BlImplementation;

/// <summary>
/// מימוש לוגי של פעולות על הזמנות.
/// כולל ניהול משלוחים, חישוב עמידה בזמנים, ובקרה על סטטוסים.
/// </summary>
internal class OrderImplementation : BlApi.IOrder
{
    private readonly IDal s_dal = DalApi.Factory.Get;

    /// <summary>
    /// מחזירה סטטיסטיקות כלליות של הזמנות.
    /// </summary>
    /// 
    
    public  int[] GetOrderStatistics(int requesterId)  // need to cHange
    {
        return OrderManager.GetOrderStatistics(requesterId);
    }

    /// <summary>
    /// מחזירה רשימת הזמנות כללית.
    /// </summary>
    public IEnumerable<OrderInList> GetOrders(int requesterId, OrderStatus? filterBy = null, object? filterValue = null, OrderStatus? sortBy = null)
    {
       return OrderManager.GetOrders(requesterId, filterBy, sortBy);
    }

    /// <summary>
    /// מחזירה הזמנה בודדת לפי מזהה.
    /// </summary>

    public  Order GetOrder(int requesterId, int orderId)
    {
        return OrderManager.GetOrder(requesterId, orderId);
    }

    /// <summary>
    /// עדכון הזמנה.
    /// </summary>
    public void UpdateOrder(int requesterId, Order order)
    {
        OrderManager.UpdateOrder(requesterId, order);
    }

    /// <summary>
    /// הוספת הזמנה חדשה למערכת.
    /// </summary>
    public void AddOrder(int requesterId, Order order)
    {
        OrderManager.AddOrder(requesterId, order);
    }

    /// <summary>
    /// ביטול הזמנה פתוחה.
    /// </summary>
    public void CancelOrder(int requesterId, int orderId)
    {
        OrderManager.CancelOrder(requesterId, orderId);
    }

    /// <summary>
    /// שיוך הזמנה לשליח (יצירת משלוח חדש).
    /// </summary>
    public void AssignOrderToCourier(int requesterId, int courierId, int orderId)
    {
          OrderManager.AssignOrderToCourier(requesterId, courierId, orderId);
    }

    /// <summary>
    /// סיום טיפול בהזמנה (עדכון סוג סיום וזמני טיפול).
    /// </summary>
    public void CompleteOrder(int requesterId, int courierId, int deliveryId, OrderStatus FinalOrderStatusSelected)
    {
       OrderManager.CompleteOrder(requesterId, courierId, deliveryId, FinalOrderStatusSelected);
    }

    /// <summary>
    /// החזרת רשימת משלוחים סגורים של שליח.
    /// </summary>
    public IEnumerable<ClosedDeliveryInList> GetClosedDeliveries(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
    {
        return OrderManager.GetClosedDeliveries(requesterId, courierId, filterBy, sortBy);
    }



    /// <summary>
    /// החזרת רשימת הזמנות פתוחות (שניתנות לשיוך).
    /// </summary>
    public IEnumerable<OpenOrderInList> GetOpenOrders(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
    {
      return  OrderManager.GetOpenOrders(requesterId, courierId, filterBy, sortBy);
    }

    //Task<(double? lat, double? lon)> GetCoordinatesAsync(string address)
    //    => OrderManager.GetCoordinatesAsync(address);

    public (double lat, double lon)? GetCoordinatesFromAddress(string address)
    {
        return OrderManager.GetCoordinatesFromAddress(address);
    }

    public void AddObserver(Action listObserver) =>
              OrderManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
            OrderManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
            OrderManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
            OrderManager.Observers.RemoveObserver(id, observer); //stage 5
}
