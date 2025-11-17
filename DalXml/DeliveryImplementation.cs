namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DalApi;
using DO;

internal class DeliveryImplementation : IDelivery
{
    static XElement Root() => XMLTools.LoadListFromXMLElement(Config.s_deliveries_xml);

    static XElement CreateElem(Delivery d) => new XElement("Delivery",
        new XElement("Id", d.Id),
        new XElement("OrderId", d.OrderId),
        new XElement("CourierId", d.CourierId),
        new XElement("DeliveryType", d.DeliveryType?.ToString()), // נשמר כמחרוזת
        d.DeliveryStartTime ,  new XElement("DeliveryStartTime", d.DeliveryStartTime),
        d.ActualDistance is null ? null : new XElement("ActualDistance", d.ActualDistance),
        d.DeliveryFinalState is null ? null : new XElement("DeliveryFinalState", d.DeliveryFinalState!.ToString()),
        d.DeliveryEndTime ,  new XElement("DeliveryEndTime", d.DeliveryEndTime)
    );

    static Delivery Parse(XElement e) => new Delivery(
        id: (int?)e.Element("Id") ?? throw new FormatException("Id missing"),
        orderId: (int?)e.Element("OrderId") ?? 0,
        courierId: (int?)e.Element("CourierId") ?? 0,
        deliveryType: e.Element("DeliveryType") is null ? null :
                         (Enum)(object)Enum.Parse<DeliveryType>((string)e.Element("DeliveryType")!),
        deliveryStartTime: (DateTime?)e.Element("DeliveryStartTime"),
        actualDistance: (double?)e.Element("ActualDistance"),
        deliveryFinalState: e.Element("DeliveryFinalState") is null ? null :
                         (Enum)(object)Enum.Parse<FinalDeliveryState>((string)e.Element("DeliveryFinalState")!),
        deliveryEndTime: (DateTime?)e.Element("DeliveryEndTime")
    );

    public void Create(Delivery item)
    {
        var root = Root();
        int id = Config.NextDeliveryId;
        if (root.Elements("Delivery").Any(x => (int?)x.Element("Id") == id))
            throw new DalAlreadyExistException($"Delivery with ID={id} already exists");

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
        root.Add(CreateElem(withId));
        XMLTools.SaveListToXMLElement(root, Config.s_deliveries_xml);
    }

    public Delivery? Read(int id)
    {
        var e = Root().Elements("Delivery").FirstOrDefault(x => (int?)x.Element("Id") == id);
        return e is null ? null : Parse(e);
    }

    public Delivery? Read(Func<Delivery, bool> filter) =>
        Root().Elements("Delivery").Select(Parse).FirstOrDefault(filter);

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
    {
        var all = Root().Elements("Delivery").Select(Parse);
        return filter is null ? all : all.Where(filter);
    }

    public void Update(Delivery item)
    {
        var root = Root();
        var e = root.Elements("Delivery").FirstOrDefault(x => (int?)x.Element("Id") == item.Id)
                ?? throw new DalDoesNotExistException($"Delivery with ID={item.Id} does Not exist");
        e.Remove();
        root.Add(CreateElem(item));
        XMLTools.SaveListToXMLElement(root, Config.s_deliveries_xml);
    }

    public void Delete(int id)
    {
        var root = Root();
        var e = root.Elements("Delivery").FirstOrDefault(x => (int?)x.Element("Id") == id)
                ?? throw new DalDoesNotExistException($"Delivery with ID={id} does Not exist");
        e.Remove();
        XMLTools.SaveListToXMLElement(root, Config.s_deliveries_xml);
    }

    public void DeleteAll()
    {
        XMLTools.SaveListToXMLElement(new XElement("ArrayOfDelivery"), Config.s_deliveries_xml);
    }
}
