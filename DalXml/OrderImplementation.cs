namespace Dal;

using System;
using System.Collections.Generic;
using System.Xml.Linq;
using DalApi;
using DO;

internal class OrderImplementation : IOrder
{
    private static string FileName => Config.s_orders_xml;

    private static XElement LoadRoot()
    {
        return XMLTools.LoadListFromXMLElement(FileName);
    }

    private static void SaveRoot(XElement root)
    {
        XMLTools.SaveListToXMLElement(root, FileName);
    }

    private static XElement MakeElem(Order o)
    {
        // כותב תמיד <Id> ושאר שדות; לשדות Nullable לא ייכתב אלמנט כשאין ערך
        var e = new XElement("Order",
            new XElement("Id", o.Id),
            new XElement("OrderType", o.OrderType.ToString()),
            o.OrderVerbalDscription is null ? null : new XElement("OrderVerbalDscription", o.OrderVerbalDscription),
            new XElement("address", o.address),
            new XElement("Latitude", o.Latitude),
            new XElement("Longitude", o.Longitude),
            new XElement("OrdererFullName", o.OrdererFullName),
            new XElement("OrdererPhoneNumber", o.OrdererPhoneNumber),
            o.OrderWeight is null ? null : new XElement("OrderWeight", o.OrderWeight),
            new XElement("OrderTimeStart", o.OrderTimeStart)
        );
        return e;
    }

    private static Order Parse(XElement e)
    {
        // בלי LINQ; גישה ישירה לאלמנטים
        int id = (int?)e.Element("Id") ?? 0;
        string? typeStr = (string?)e.Element("OrderType");
        BurgerOrderType type = BurgerOrderType.Fries;
        if (!string.IsNullOrEmpty(typeStr))
            type = Enum.Parse<BurgerOrderType>(typeStr);

        return new Order(
            id: id,
            orderType: type,
            orderVerbalDscription: (string?)e.Element("OrderVerbalDscription"),
            address: (string?)e.Element("address") ?? "",
            latitude: (double?)e.Element("Latitude") ?? 0,
            longitude: (double?)e.Element("Longitude") ?? 0,
            ordererFullName: (string?)e.Element("OrdererFullName") ?? "",
            ordererPhoneNumber: (string?)e.Element("OrdererPhoneNumber") ?? "",
            orderWeight: (double?)e.Element("OrderWeight"),
            orderTimeStart: (DateTime?)e.Element("OrderTimeStart") ?? DateTime.MinValue
        );
    }

    public void Create(Order item)
    {
        var root = LoadRoot();

        var withId = new Order(
            id: Config.NextOrderId,                // ← מזהה רץ
            orderType: item.OrderType,
            orderVerbalDscription: item.OrderVerbalDscription,
            address: item.address,
            latitude: item.Latitude,
            longitude: item.Longitude,
            ordererFullName: item.OrdererFullName,
            ordererPhoneNumber: item.OrdererPhoneNumber,
            orderWeight: item.OrderWeight,
            orderTimeStart: item.OrderTimeStart
        );

        foreach (var el in root.Elements("Order"))
        {
            if (((int?)el.Element("Id") ?? -1) == withId.Id)
                throw new DalAlreadyExistException($"Order with ID={withId.Id} already exists");
        }

        root.Add(MakeElem(withId));
        SaveRoot(root);
    }


    public Order? Read(int id)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Order"))
        {
            if (((int?)el.Element("Id") ?? -1) == id)
                return Parse(el);
        }
        return null;
    }

    public Order? Read(Func<Order, bool> filter)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Order"))
        {
            var ord = Parse(el);
            if (filter(ord))
                return ord;
        }
        return null;
    }

    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Order"))
        {
            var ord = Parse(el);
            if (filter is null || filter(ord))
                yield return ord;
        }
    }

    public void Update(Order item)
    {
        var root = LoadRoot();
        XElement? toRemove = null;

        foreach (var el in root.Elements("Order"))
        {
            if (((int?)el.Element("Id") ?? -1) == item.Id)
            {
                toRemove = el;
                break;
            }
        }

        if (toRemove is null)
            throw new DalDoesNotExistException($"Order with ID={item.Id} does Not exist");

        toRemove.Remove();
        root.Add(MakeElem(item));
        SaveRoot(root);
    }

    public void Delete(int id)
    {
        var root = LoadRoot();
        XElement? toRemove = null;

        foreach (var el in root.Elements("Order"))
        {
            if (((int?)el.Element("Id") ?? -1) == id)
            {
                toRemove = el;
                break;
            }
        }

        if (toRemove is null)
            throw new DalDoesNotExistException($"Order with ID={id} does Not exist");

        toRemove.Remove();
        SaveRoot(root);
    }

    public void DeleteAll()
    {
        SaveRoot(new XElement("ArrayOfOrder"));
    }
}
