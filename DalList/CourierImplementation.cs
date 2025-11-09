
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == item.Id);
        if (courierExists)
        {
            throw new Exception($"this Courier Object id: {item.Id} is already exist");
        }
        else {
            DataSource.Couriers.Add(item);
        }

        
    }

    public void Delete(int id)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == id);
        if (!courierExists)
        {
            throw new Exception($"this Courier Object id: {id} is NOT exist");
        }
        for (int i = 0; i < DataSource.Couriers.Count-1; i++)
        {
            if (DataSource.Couriers[i].Id == id)
            {
                DataSource.Couriers.RemoveAt(i);
                break;
            }
        }
    }

    public void DeleteAll()
    {
        for (int i = 0; i < DataSource.Couriers.Count - 1; i++)
            {
                DataSource.Couriers.RemoveAt(i);
            }
    }

    public Courier? Read(int id)
    {
        return DataSource.Couriers.Find(o => o.Id == id);
    }

    public List<Courier> ReadAll()
    {
        return new List<Courier>(DataSource.Couriers);
    }

    public void Update(Courier item)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == item.Id);
        if (!courierExists)
        {
            throw new Exception($"this Courier Object id: {item.Id} is NOT exist");
        }
        for (int i = 0; i < DataSource.Couriers.Count - 1; i++)
        {
            if (DataSource.Couriers[i].Id == item.Id)
            {
                DataSource.Couriers[i] = item;
                break;
            }
        }

    }
}
