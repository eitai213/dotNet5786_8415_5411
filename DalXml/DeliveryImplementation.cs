namespace Dal;

using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

internal class DeliveryImplementation : IDelivery
{
    static XElement Root() => XMLTools.LoadListFromXMLElement(Config.s_deliverys_xml);

    // backward-compatible wrappers used elsewhere in file
    static XElement LoadRoot() => Root();
    static void SaveRoot(XElement root) => XMLTools.SaveListToXMLElement(root, Config.s_deliverys_xml);
    static XElement MakeElem(Delivery d) => CreateElem(d);

    static XElement CreateElem(Delivery d) => new XElement("Delivery",
        new XElement("Id", d.Id),
        new XElement("OrderId", d.OrderId),
        new XElement("CourierId", d.CourierId),
        d.DeliveryType is null ? null : new XElement("DeliveryType", d.DeliveryType.ToString()), // saved as string
        d.DeliveryStartTime == default ? null : new XElement("DeliveryStartTime", d.DeliveryStartTime),
        d.ActualDistance is null ? null : new XElement("ActualDistance", d.ActualDistance),
        d.DeliveryFinalState is null ? null : new XElement("DeliveryFinalState", d.DeliveryFinalState!.ToString()),
        d.DeliveryEndTime is null ? null : new XElement("DeliveryEndTime", d.DeliveryEndTime)
    );

    // safe parser helper
    private static DateTime? ParseNullableDateTime(XElement? el)
    {
        if (el is null) return null;
        var s = (string?)el;
        if (string.IsNullOrWhiteSpace(s)) return null;
        return DateTime.TryParse(s, out var dt) ? dt : throw new FormatException($"can't convert element '{el.Name}' value '{s}' to DateTime");
    }

    static Delivery Parse(XElement e)
    {
        int id = (int?)e.Element("Id") ?? throw new FormatException("Id missing");
        int orderId = (int?)e.Element("OrderId") ?? 0;
        int courierId = (int?)e.Element("CourierId") ?? 0;

        string? dtStr = (string?)e.Element("DeliveryType");
        TransportType? dType = string.IsNullOrWhiteSpace(dtStr) ? null : (TransportType)Enum.Parse<TransportType>(dtStr!);

        string? fsStr = (string?)e.Element("DeliveryFinalState");
        OrderStatus? fState = string.IsNullOrWhiteSpace(fsStr) ? null : (OrderStatus)Enum.Parse<OrderStatus>(fsStr!);

        DateTime? start = ParseNullableDateTime(e.Element("DeliveryStartTime"));
        double? actual = (double?)e.Element("ActualDistance");
        DateTime? end = ParseNullableDateTime(e.Element("DeliveryEndTime"));

        return new Delivery(id, orderId, courierId, dType, start, actual, fState, end);
    }

    public void Create(Delivery item)
    {
        var root = LoadRoot();

        // מזהה רץ אם נכנס 0
        int id = item.Id == 0 ? Config.NextDeliveryId : item.Id;

        // בדיקת כפילות ללא LINQ
        foreach (var el in root.Elements("Delivery"))
        {
            if (((int?)el.Element("Id") ?? -1) == id)
                throw new DalAlreadyExistException($"Delivery with ID={id} already exists");
        }

        var withId = new Delivery(
            id,
            item.OrderId,
            item.CourierId,
            item.DeliveryType,
            item.DeliveryStartTime,
            item.ActualDistance,
            item.DeliveryFinalState,
            item.DeliveryEndTime
        );

        root.Add(MakeElem(withId));
        SaveRoot(root);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(int id)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Delivery"))
        {
            if (((int?)el.Element("Id") ?? -1) == id)
                return Parse(el);
        }
        return null;
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Delivery"))
        {
            var d = Parse(el);
            if (filter(d))
                return d;
        }
        return null;
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
    {
        var root = LoadRoot();
        foreach (var el in root.Elements("Delivery"))
        {
            var d = Parse(el);
            if (filter is null || filter(d))
                yield return d;
        }
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Delivery item)
    {
        var root = LoadRoot();
        XElement? toRemove = null;

        foreach (var el in root.Elements("Delivery"))
        {
            if (((int?)el.Element("Id") ?? -1) == item.Id)
            {
                toRemove = el;
                break;
            }
        }
        if (toRemove is null)
            throw new DalDoesNotExistException($"Delivery with ID={item.Id} does Not exist");

        toRemove.Remove();
        root.Add(MakeElem(item));
        SaveRoot(root);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var root = LoadRoot();
        XElement? toRemove = null;

        foreach (var el in root.Elements("Delivery"))
        {
            if (((int?)el.Element("Id") ?? -1) == id)
            {
                toRemove = el;
                break;
            }
        }
        if (toRemove is null)
            throw new DalDoesNotExistException($"Delivery with ID={id} does Not exist");

        toRemove.Remove();
        SaveRoot(root);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        SaveRoot(new XElement("ArrayOfDelivery"));
    }
}
