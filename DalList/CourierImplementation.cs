
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class CourierImplementation : ICourier
{

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Courier item)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == item.Id);
        if (courierExists)
        {
            throw new DalAlreadyExistException($"Courier with ID={item.Id} already exists");
        }
        else {
            DataSource.Couriers.Add(item);
        }

        
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == id);
        if (!courierExists)
        {
            throw new DalDoesNotExistException($"Courier with ID={id} does Not exist");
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

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        for (int i = 0; i < DataSource.Couriers.Count - 1; i++)
            {
                DataSource.Couriers.RemoveAt(i);
            }
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter)
    {
        return DataSource.Couriers.FirstOrDefault(filter);   // מחזיר את האובייקט הראשון שמחזיר אמת בפונקציית הפילטר<. ואם אין כזה מחזיר נאל

    }



    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)
    {
        return DataSource.Couriers.FirstOrDefault(o => o.Id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null) //stage 2
    {
        if (filter == null)
        {
           return DataSource.Couriers.Select(item => item);
        }
        else
        {
           return DataSource.Couriers.Where(filter);
        }
    }


    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == item.Id);
        if (!courierExists)
        {
            throw new DalDoesNotExistException($"Courier with ID={item.Id} does Not exist");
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
