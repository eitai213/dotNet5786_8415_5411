namespace Dal;

using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class OrderImplementation : IOrder
{
    public void Create(Order item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);
        // מזהה רץ
        var newItem = new Order(id:Config.NextOrderId,
            item.OrderType,
            item.OrderVerbalDscription,
            item.address,
            item.Latitude,
            item.Longitude,
            item.OrdererFullName,
            item.OrdererPhoneNumber,
            item.OrderWeight,
            item.OrderTimeStart
        );
        list.Add(newItem);
        XMLTools.SaveListToXMLSerializer(list, Config.s_orders_xml);
    }

    public Order? Read(int id) =>
        XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml).FirstOrDefault(o => o.Id == id);

    public Order? Read(System.Func<Order, bool> filter) =>
        XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml).FirstOrDefault(filter);

    public IEnumerable<Order> ReadAll(System.Func<Order, bool>? filter = null)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);
        return filter is null ? list : list.Where(filter);
    }

    public void Update(Order item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);
        if (list.RemoveAll(o => o.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Order with ID={item.Id} does Not exist");
        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_orders_xml);
    }

    public void Delete(int id)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);
        if (list.RemoveAll(o => o.Id == id) == 0)
            throw new DalDoesNotExistException($"Order with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(list, Config.s_orders_xml);
    }

    public void DeleteAll() =>
        XMLTools.SaveListToXMLSerializer(new List<Order>(), Config.s_orders_xml);
}
