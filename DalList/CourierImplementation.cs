
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class CourierImplementation : ICourier
{
    public void Create(ICourier item)
    {
        //bool courierExists = DataSource.Couriers.Any(courier => courier. == item.Id);
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public void DeleteAll()
    {
        throw new NotImplementedException();
    }

    public ICourier? Read(int id)
    {
        DO.Courier? foundCourier = DataSource.Couriers.FirstOrDefault(courier => courier.id == id);
        throw new NotImplementedException();
    }

    public List<ICourier> ReadAll()
    {
        throw new NotImplementedException();
    }

    public void Update(ICourier item)
    {
        throw new NotImplementedException();
    }
}
