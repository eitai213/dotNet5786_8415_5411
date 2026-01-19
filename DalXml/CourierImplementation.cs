namespace Dal;

using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

internal class CourierImplementation : ICourier
{
    static string FileName => Config.s_couriers_xml;

    static XElement Root() => XMLTools.LoadListFromXMLElement(FileName);//remember why XElment is better then serilized......

    static XElement CreateElem(Courier c) => new XElement("Courier",
        new XElement("Id", c.Id),
        new XElement("Name", c.Name),
        new XElement("PhoneNumber", c.PhoneNumber),
        new XElement("Email", c.Email),
        new XElement("Password", c.Password),
        new XElement("IsActive", c.IsActive),
        c.MaximumDistanceToDelivery is null ? null : new XElement("MaximumDistanceToDelivery", c.MaximumDistanceToDelivery),
        new XElement("StartTimeOfWork", c.StartTimeOfWork),
        new XElement("OrderType", c.OrderType.ToString())
    );

    static Courier Parse(XElement e) => new Courier(
        id: (int?)e.Element("Id") ?? 0,
        name: (string?)e.Element("Name") ?? "",
        phone: (string?)e.Element("PhoneNumber") ?? "",
        email: (string?)e.Element("Email") ?? "",
        password: (string?)e.Element("Password") ?? "",
        isActive: (bool?)e.Element("IsActive") ?? false,
        maxDistance: (double?)e.Element("MaximumDistanceToDelivery"),
        startTime: (DateTime?)e.Element("StartTimeOfWork") ?? DateTime.MinValue,
        OrderTypeVehcile: Enum.Parse<TransportType>((string?)e.Element("OrderType") ?? "Foot")
    );


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Courier item)
    {
        var root = Root();
        if (root.Elements("Courier").Any(x => (int?)x.Element("Id") == item.Id))
            throw new DalAlreadyExistException($"Courier with ID={item.Id} already exists");
        root.Add(CreateElem(item));
        XMLTools.SaveListToXMLElement(root, FileName);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)
    {
        var e = Root().Elements("Courier").FirstOrDefault(x => (int?)x.Element("Id") == id);
        return e is null ? null : Parse(e);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter) =>
        Root().Elements("Courier").Select(Parse).FirstOrDefault(filter);


    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null)
    {
        var all = Root().Elements("Courier").Select(Parse);
        return filter is null ? all : all.Where(filter);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        var root = Root();
        var e = root.Elements("Courier").FirstOrDefault(x => (int?)x.Element("Id") == item.Id)
                ?? throw new DalDoesNotExistException($"Courier with ID={item.Id} does Not exist");
        e.Remove();
        root.Add(CreateElem(item));
        XMLTools.SaveListToXMLElement(root, FileName);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var root = Root();
        var e = root.Elements("Courier").FirstOrDefault(x => (int?)x.Element("Id") == id)
                ?? throw new DalDoesNotExistException($"Courier with ID={id} does Not exist");
        e.Remove();
        XMLTools.SaveListToXMLElement(root, FileName);
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLElement(new XElement("ArrayOfCourier"), FileName);
    }
}
