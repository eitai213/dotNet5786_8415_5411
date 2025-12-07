using BL;
using BlApi;
using BO;
using DalApi;
using Helpers;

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
    
    public int[] GetOrderStatistics(int requesterId)  // need to cHange
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can view statistics");

            var orders = s_dal.Order.ReadAll();
            int open = orders.Count();
            return new int[] { open };
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to calculate order statistics", ex);
        }
    }

    /// <summary>
    /// מחזירה רשימת הזמנות כללית.
    /// </summary>
    public IEnumerable<OrderInList> GetOrders(int requesterId, OrderStatus? filterBy = null, object? filterValue = null, BurgerOrderType? sortBy = null)
    {
        try // need to change method
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can view orders");

            var orders = s_dal.Order.ReadAll();

            var list = orders.Select(o => new OrderInList
            {
                
                DeliveryId = OrderManager.GetDeliveryId(o.Id),
                OrderId = o.Id,
                BurgerOrderType = (BurgerOrderType)o.OrderType,
                AirDistance = OrderManager.GetAirDistance(o),
                Status = OrderManager.GetOrderStatus(o.Id),
                ScheduleStatus = OrderManager.GetScheduleStatus(o),
                TimeRemaining = OrderManager.GetTimeRemaining(o,null),
                ProcessingTime = OrderManager.GetProcessingTime(o.Id),
                AmountOfDeliveries = OrderManager.GetAmountOfDeliveries(o.Id)
            });

            return list;
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to load order list", ex);
        }
    }

    /// <summary>
    /// מחזירה הזמנה בודדת לפי מזהה.
    /// </summary>
    public Order GetOrder(int requesterId, int orderId)
    {
        try
        {
            var o = s_dal.Order.Read(orderId)
                ?? throw new BlDoesNotExistException("Order not found");

            return ConvertToBO(o);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Order not found", ex);
        }
    }

    /// <summary>
    /// עדכון הזמנה.
    /// </summary>
    public void UpdateOrder(int requesterId, Order order)
    {
        try
        {
            var existing = s_dal.Order.Read(order.Id);
            if (existing == null)
                throw new BlDoesNotExistException("Order not found for update");

            s_dal.Order.Update(new DO.Order(order.Id,
                (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                order.DeliveryAddress, order.Latitude, order.Longitude,
                order.CustomerName, order.CustomerPhone,
                order.WeightOfDelivery, order.OrderCreationTime));
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Order not found", ex);
        }
    }

    /// <summary>
    /// הוספת הזמנה חדשה למערכת.
    /// </summary>
    public void AddOrder(int requesterId, Order order)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can add an order");

            s_dal.Order.Create(new DO.Order(0,
                (DO.BurgerOrderType)order.BurgerOrderType, order.Description,
                order.DeliveryAddress, order.Latitude, order.Longitude,
                order.CustomerName, order.CustomerPhone,
                order.WeightOfDelivery, s_dal.Config.Clock));
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Order already exists", ex);
        }
    }

    /// <summary>
    /// ביטול הזמנה פתוחה.
    /// </summary>
    public void CancelOrder(int requesterId, int orderId)
    {
        try
        {
            var order = s_dal.Order.Read(orderId);
            if (order == null)
                throw new BlDoesNotExistException("Order not found");

            // ניתן לבטל רק אם ההזמנה לא בטיפול ולא סגורה
            s_dal.Order.Delete(orderId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Order not found", ex);
        }
    }

    /// <summary>
    /// שיוך הזמנה לשליח (יצירת משלוח חדש).
    /// </summary>
    public void AssignOrderToCourier(int requesterId, int courierId, int orderId)
    {
        try
        {
            var order = s_dal.Order.Read(orderId)
                ?? throw new BlDoesNotExistException("Order not found");
            var courier = s_dal.Courier.Read(courierId)
                ?? throw new BlDoesNotExistException("Courier not found");

            // יצירת רשומת משלוח חדשה
            double airDistance = OrderManager.GetAirDistance(order);
            s_dal.Delivery.Create(new DO.Delivery(
                id: 0,
                orderId: order.Id,
                courierId: courier.Id,
                deliveryType: (DO.TransportType)courier.OrderType,
                deliveryStartTime: AdminManager.GetClock(),
                actualDistance: airDistance,
                deliveryFinalState: null,
                deliveryEndTime: null
            ));
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Delivery already exists", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to assign order to courier", ex);
        }
    }

    /// <summary>
    /// סיום טיפול בהזמנה (עדכון סוג סיום וזמני טיפול).
    /// </summary>
    public void CompleteOrder(int requesterId, int courierId, int deliveryId)
    {
        try
        {
            var delivery = s_dal.Delivery.Read(deliveryId)
                ?? throw new BlDoesNotExistException("Delivery not found");

            // עדכון זמני סיום
            DateTime endTime = AdminManager.GetClock();
            double processingTime = (endTime - delivery.DeliveryStartTime).TotalMinutes;

            // עדכון הסטטוס
            delivery.DeliveryEndTime = endTime;
            delivery.DeliveryFinalState = BO.DeliveryFinalStatus.Delivered;

            // עדכון הזמנה מתאימה
            var order = s_dal.Order.Read(delivery.OrderId);
            if (order != null)
            {
                // כאן נוכל לחשב עמידה בלו"ז
                OrderStatus status = OrderStatus.Delivered;
                s_dal.Order.Update(order with { OrderType = order.OrderType });
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Delivery not found", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to complete order", ex);
        }
    }

    /// <summary>
    /// החזרת רשימת משלוחים סגורים של שליח.
    /// </summary>
    public IEnumerable<ClosedDeliveryInList> GetClosedDeliveries(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
    {
        try
        {

            var deliveries = s_dal.Delivery.ReadAll() .Where(d => d.CourierId == courierId && d.DeliveryFinalState != null);
            return deliveries.Select(d => new ClosedDeliveryInList
            {

                DeliveryId = d.Id,

                OrderId = d.OrderId,

                Status = (DeliveryFinalStatus)d.DeliveryFinalState!,

                ActualDistance = OrderManager.CalculateActualDistance(null),

                ProcessingTime = OrderManager.GetProcessingTime(d.OrderId)

            });

        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to load closed deliveries", ex);
        }
    }



    /// <summary>
    /// החזרת רשימת הזמנות פתוחות (שניתנות לשיוך).
    /// </summary>
    public IEnumerable<OpenOrderInList> GetOpenOrders(int requesterId, int courierId, OrderStatus? filterBy = null, OrderStatus? sortBy = null)
    {
        try
        {
            var orders = s_dal.Order.ReadAll();

            var list = orders.Select(o => new OpenOrderInList
            {
                OrderId = o.Id,
                BurgerOrderType = (BurgerOrderType)o.OrderType,
                AirDistance = OrderManager.GetAirDistance(o),
                ActualDistance = OrderManager.CalculateActualDistance(o), /// כאן צריך להשתמש ב Google map
                TimeRemaining = OrderManager.GetTimeRemaining(o, null),
            });

            return list;
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to load open orders", ex);
        }
    }

    /// <summary>
    /// ממירה אובייקט DO.Order ל-BO.Order מלא.
    /// </summary>
    private Order ConvertToBO(DO.Order o)
    {
        return new Order
        {
            Id = o.Id,
            BurgerOrderType = (BurgerOrderType)o.OrderType,
            Description = o.OrderVerbalDscription,
            DeliveryAddress = o.address,
            Latitude = o.Latitude,
            Longitude = o.Longitude,
            CustomerName = o.OrdererFullName,
            CustomerPhone = o.OrdererPhoneNumber,
            WeightOfDelivery = (int)(o.OrderWeight ?? 0),
            OrderCreationTime = o.OrderTimeStart,
            CurrentStatus = OrderManager.GetOrderStatus(o.Id),
            ScheduleStatus = OrderManager.GetScheduleStatus(o)
        };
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
