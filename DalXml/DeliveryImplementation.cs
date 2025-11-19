namespace Dal;

using System;
using System.Collections.Generic;
using System.Xml.Linq;
using DalApi;
using DO;

internal class DeliveryImplementation : IDelivery
{
    private static string FileName => Config.s_deliverys_xml;

    private static XElement LoadRoot()
    {
        // מוודא שתמיד חוזרים עם root קיים
        try
        {
            return XMLTools.LoadListFromXMLElement(FileName);
        }
        catch
        {
            var root = new XElement("ArrayOfDelivery");
            XMLTools.SaveListToXMLElement(root, FileName);
            return root;
        }
    }

    private static void SaveRoot(XElement root) =>
        XMLTools.SaveListToXMLElement(root, FileName);

    private static XElement MakeElem(Delivery d) => new XElement("Delivery",
        new XElement("Id", d.Id),
        new XElement("OrderId", d.OrderId),
        new XElement("CourierId", d.CourierId),
        new XElement("DeliveryType", d.DeliveryType?.ToString()),
        new XElement("DeliveryStartTime", d.DeliveryStartTime),          // DateTime אצלך לא nullable – תמיד נכתב
        d.ActualDistance is null ? null : new XElement("ActualDistance", d.ActualDistance),
        d.DeliveryFinalState is null ? null : new XElement("DeliveryFinalState", d.DeliveryFinalState!.ToString()),
        new XElement("DeliveryEndTime", d.DeliveryEndTime)               // גם זה לא nullable אצלך – תמיד נכתב
    );

    private static Delivery Parse(XElement e)
    {
        int id = (int?)e.Element("Id") ?? 0;
        int orderId = (int?)e.Element("OrderId") ?? 0;
        int courierId = (int?)e.Element("CourierId") ?? 0;

        string? dtStr = (string?)e.Element("DeliveryType");
        Enum? dType = string.IsNullOrEmpty(dtStr) ? null : (Enum)(object)Enum.Parse<DeliveryType>(dtStr);

        string? fsStr = (string?)e.Element("DeliveryFinalState");
        Enum? fState = string.IsNullOrEmpty(fsStr) ? null : (Enum)(object)Enum.Parse<FinalDeliveryState>(fsStr);

        DateTime start = (DateTime?)e.Element("DeliveryStartTime") ?? DateTime.MinValue;
        double? actual = (double?)e.Element("ActualDistance");
        DateTime end = (DateTime?)e.Element("DeliveryEndTime") ?? DateTime.MinValue;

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

    public void DeleteAll()
    {
        SaveRoot(new XElement("ArrayOfDelivery"));
    }
}
