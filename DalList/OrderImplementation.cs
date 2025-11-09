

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
           )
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
        throw new NotImplementedException();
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
        int OrderIdToUpdate = item.Id;
        Delete(OrderIdToUpdate);

        DataSource.Orders.Add(item);
    }


}
