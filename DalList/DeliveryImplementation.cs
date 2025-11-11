namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

internal class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item)
    {
        // Use the 'with' expression to create a new Delivery with a new Id.
        Delivery updateItem = new Delivery(
            Config.NextDeliveryId,
            item.OrderId,
            item.CourierId,
            item.DeliveryType,
            item.DeliveryStartTime,
            item.ActualDistance,
            item.DeliveryFinalState,
            item.DeliveryEndTime
        );
        DataSource.Deliverys.Add(updateItem);
    }

    public void Delete(int id)
    {
        bool deliveryExist = DataSource.Deliverys.Any(deliver => deliver.Id == id);
        if (!deliveryExist)
        {
            throw new DalDoesNotExistException($"Deliver with ID={id} does Not exist");
        }
        for ( int i=0; i < DataSource.Deliverys.Count -1; i++)
        {
            if (DataSource.Deliverys[i].Id == id)
            {
                DataSource.Deliverys.RemoveAt(i);
            }
        }
    }
    public void DeleteAll()
    {
        for(int i = 0; i < DataSource.Deliverys.Count -1; i++)
        {
            DataSource.Deliverys.RemoveAt(i);
        }
    }

    public Delivery? Read(Func<Delivery, bool> filter)
    {
        return DataSource.Deliverys.FirstOrDefault(filter);   // מחזיר את האובייקט הראשון שמחזיר אמת בפונקציית הפילטר<. ואם אין כזה מחזיר נאל

    }
    public Delivery? Read(int id)
    {

        return DataSource.Deliverys.FirstOrDefault(o => o.Id == id);
    }

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null) //stage 2
    {
        if (filter == null)
        {
            return DataSource.Deliverys.Select(item => item).ToList();
        }
        else
        {
            return DataSource.Deliverys.Where(filter).ToList();  // הוספנו ToList() כדי שיחזור עותק של הרשימה השתמשנו משום שלא השתמשנו בלינק קיו
        }
    }

    public void Update(Delivery item)
    {
        bool deliveryExist = DataSource.Deliverys.Any(deliver => deliver.Id == item.Id);
        if (!deliveryExist)
        {
            throw new DalDoesNotExistException($"Deliver with ID={item.Id} does Not exist");
        }
        for (int i = 0; i < DataSource.Deliverys.Count - 1; i++)
        {
            if (DataSource.Deliverys[i].Id == item.Id)
            {
                DataSource.Deliverys[i] = item;
                break;
            }
        }
    }
}
