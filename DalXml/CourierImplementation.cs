namespace Dal;

using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        if (list.Any(c => c.Id == item.Id))
            throw new DalAlreadyExistException($"Courier with ID={item.Id} already exists");
        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }

    public Courier? Read(int id) =>
        XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml).FirstOrDefault(c => c.Id == id);

    public Courier? Read(System.Func<Courier, bool> filter) =>
        XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml).FirstOrDefault(filter);

    public IEnumerable<Courier> ReadAll(System.Func<Courier, bool>? filter = null)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        return filter is null ? list : list.Where(filter);
    }

    public void Update(Courier item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        if (list.RemoveAll(c => c.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Courier with ID={item.Id} does Not exist");
        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }

    public void Delete(int id)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        if (list.RemoveAll(c => c.Id == id) == 0)
            throw new DalDoesNotExistException($"Courier with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }

    public void DeleteAll() =>
        XMLTools.SaveListToXMLSerializer(new List<Courier>(), Config.s_couriers_xml);
}
