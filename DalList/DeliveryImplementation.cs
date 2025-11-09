namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class DeliveryImplementation : IDelivery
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
            throw new Exception($"this Deliver Object id: {id} is NOT exist");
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

    public Delivery? Read(int id)
    {

        return DataSource.Deliverys.Find(o => o.Id == id);
    }

    public List<Delivery> ReadAll()
    {
        return new List<Delivery>(DataSource.Deliverys);
    }

    public void Update(Delivery item)
    {
        bool deliveryExist = DataSource.Deliverys.Any(deliver => deliver.Id == item.Id);
        if (!deliveryExist)
        {
            throw new Exception($"this Deliver Object id: {item.Id} is NOT exist");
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
