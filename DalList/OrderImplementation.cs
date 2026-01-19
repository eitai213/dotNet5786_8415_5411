
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class OrderImplementation : IOrder
{


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Order item)
    {
        int newId = Config.NextOrderId;

        Order newOrder = new Order(newId,
        item.OrderType,
            item.OrderVerbalDscription,
            item.address,
            item.Latitude,
            item.Longitude,
            item.OrdererFullName,
            item.OrdererPhoneNumber,
            item.OrderTimeStart
        );

        DataSource.Orders.Add(newOrder);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Order? OrderAdress = Read(id);
        if (OrderAdress == null)
            throw new DalDoesNotExistException($"Order with ID {id} not found, cannot delete.");
        else
           DataSource.Orders.Remove(OrderAdress);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Orders.Clear();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        return DataSource.Orders.FirstOrDefault(filter);   // מחזיר את האובייקט הראשון שמחזיר אמת בפונקציית הפילטר<. ואם אין כזה מחזיר נאל

    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        Order? foundOrder = DataSource.Orders.FirstOrDefault(Order => Order.Id == id);

        // if it exsit return address to Order, if it doesnt return null
        return foundOrder;
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        if (filter == null)
        {
            // החזר עותק בטוח של כל הרשימה
            return DataSource.Orders.ToList();
        }
        else
        {
            // סנן, ואז החזר עותק בטוח של התוצאות
            return DataSource.Orders.Where(filter).ToList();
        }
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        int index = DataSource.Orders.FindIndex(order => order.Id == item.Id);

        if (index == -1) // FindIndex מחזיר -1 אם שום דבר לא נמצא
        {
            throw new DalDoesNotExistException($"Order with ID {item.Id} not found, cannot update.");
        }
        else
        {
            DataSource.Orders[index] = item;
        }
    }


}
