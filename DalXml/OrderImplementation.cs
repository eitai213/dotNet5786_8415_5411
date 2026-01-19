namespace Dal;

using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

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
            new XElement("OrderTimeStart", o.OrderTimeStart)
        );
        return e;
    }

    private static Order Parse(XElement e)
    {
        // בלי LINQ; גישה ישירה לאלמנטים
        int id = (int?)e.Element("Id") ?? 0;
        string? typeStr = (string?)e.Element("OrderType");
        DO.BurgerOrderType type = BurgerOrderType.Fries;
        if (!string.IsNullOrEmpty(typeStr))
            type = Enum.Parse<BurgerOrderType>(typeStr);

        // Use positional parameters as per the record definition
        return new Order(
            id,
            type,
            (string?)e.Element("OrderVerbalDscription"),
            (string?)e.Element("address") ?? "",
            (double?)e.Element("Latitude") ?? 0,
            (double?)e.Element("Longitude") ?? 0,
            (string?)e.Element("OrdererFullName") ?? "",
            (string?)e.Element("OrdererPhoneNumber") ?? "",
            (DateTime?)e.Element("OrderTimeStart") ?? DateTime.MinValue
        );
    }



    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Order item)
    {
        var root = LoadRoot();

        // Use positional parameters as per the record definition
        var withId = new Order(
            Config.NextOrderId,                // ← מזהה רץ
            item.OrderType,
            item.OrderVerbalDscription,
            item.address,
            item.Latitude,
            item.Longitude,
            item.OrdererFullName,
            item.OrdererPhoneNumber,
            item.OrderTimeStart
        );

        foreach (var el in root.Elements("Order"))
        {
            if (((int?)el.Element("Id") ?? -1) == withId.Id)
                throw new DalAlreadyExistException($"Order with ID={withId.Id} already exists");
        }

        root.Add(MakeElem(withId));
        SaveRoot(root);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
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


    [MethodImpl(MethodImplOptions.Synchronized)]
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


    [MethodImpl(MethodImplOptions.Synchronized)]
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


    [MethodImpl(MethodImplOptions.Synchronized)]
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


    [MethodImpl(MethodImplOptions.Synchronized)]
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


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        SaveRoot(new XElement("ArrayOfOrder"));
    }
}
