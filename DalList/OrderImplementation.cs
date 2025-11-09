

namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class OrderImplementation : IOrder
{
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
            item.OrderVolue,
            item.OrderWeight,
            item.isFragile,
            item.OrderTimeStart
        );

        DataSource.Orders.Add(newOrder);
    }

    public void Delete(int id)
    {
        Order? OrderAdress = Read(id);
        if (OrderAdress == null)
            throw new Exception("Order with this id does not exsit");
        else
           DataSource.Orders.Remove(OrderAdress);
    }

    public void DeleteAll()
    {
        DataSource.Orders.Clear();
    }

    public Order? Read(int id)
    {
        Order? foundOrder = DataSource.Orders.FirstOrDefault(Order => Order.Id == id);

        // if it exsit return address to Order, if it doesnt return null
        return foundOrder;
    }

    public List<Order> ReadAll()
    {
        return new List<Order>(DataSource.Orders);
    }

    public void Update(Order item)
    {
        int index = DataSource.Orders.FindIndex(order => order.Id == item.Id);

        if (index == -1) // FindIndex מחזיר -1 אם שום דבר לא נמצא
        {
            throw new Exception($"Order with ID {item.Id} not found, cannot update.");
        }
        else
        {
            DataSource.Orders[index] = item;
        }
    }


}
