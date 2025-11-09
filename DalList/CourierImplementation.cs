
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        bool courierExists = DataSource.Couriers.Any(courier => courier.Id == item.Id);
        if (courierExists) {
            throw new Exception("cccc");
        }

        
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public void DeleteAll()
    {
        throw new NotImplementedException();
    }

    public Courier? Read(int id)
    {
        return DataSource.Couriers.Find(o => o.Id == id);
    }

    public List<Courier> ReadAll()
    {
        throw new NotImplementedException();
    }

    public void Update(Courier item)
    {
        throw new NotImplementedException();
    }
}
