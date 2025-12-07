using BL;
using BlApi;
using BO;
using DalApi;
using Helpers;

namespace BlImplementation;

/// <summary>
/// מימוש לוגי של פעולות שליח.
/// </summary>
internal class CourierImplementation : BlApi.ICourier
{
    private readonly IDal s_dal = DalApi.Factory.Get;

    public string Login(int id, string? password = null)
    {
        return CourierManager.Login(id, password);
    }

    public IEnumerable<CourierInList> GetCouriers(int requesterId, bool? isActiveFilter = null, CourierSortField? sortBy = null)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can view courier list");

            var couriers = s_dal.Courier.ReadAll()
                .Select(c => new CourierInList
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    TransportType = (TransportType)c.OrderType,
                    StartTime = c.StartTimeOfWork,
                    TotalLateOrders = CourierManager.TotalLateOrders(c.Id),
                    TotalOnTimeOrders = CourierManager.TotalOnTimeOrders(c.Id)
                });

            if (isActiveFilter.HasValue)
                couriers = couriers.Where(c => c.IsActive == isActiveFilter.Value);

            return couriers;
        }
        catch (DO.DalXMLFileLoadCreateException ex)
        {
            throw new BlInvalidActionException("Failed to load courier list", ex);
        }
    }

    public Courier GetCourier(int requesterId, int courierId)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can view courier");
            var c = s_dal.Courier.Read(courierId)
                ?? throw new BlDoesNotExistException("Courier not found");

            return new Courier
            {
                Id = c.Id,
                Name = c.Name,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Password = c.Password,
                IsActive = c.IsActive,
                MaxDistance = c.MaximumDistanceToDelivery,
                TransportType = (TransportType)c.OrderType,
                StartTime = c.StartTimeOfWork
            };
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Courier not found", ex);
        }
        catch (Exception ex)
        {
            throw new BlInvalidActionException("Failed to retrieve courier", ex);
        }
    }

    public void UpdateCourier(int requesterId, Courier courier)
    {

        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can update courier");
            s_dal.Courier.Update(new DO.Courier(
                courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                courier.Password, courier.IsActive, courier.MaxDistance,
                courier.StartTime, (DO.TransportType)courier.TransportType
            ));
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Courier not found for update", ex);
        }
    }

    public void AddCourier(int requesterId, Courier courier)
    {
        try
        {

            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can add a courier");

            s_dal.Courier.Create(new DO.Courier(
                courier.Id, courier.Name, courier.PhoneNumber, courier.Email,
                courier.Password, courier.IsActive, courier.MaxDistance,
                courier.StartTime, (DO.TransportType)courier.TransportType
            ));
        }
        catch (DO.DalAlreadyExistException ex)
        {
            throw new BlAlreadyExistsException("Courier already exists", ex);
        }
    }

    public void DeleteCourier(int requesterId, int courierId)
    {
        try
        {
            if (requesterId != s_dal.Config.bossId)
                throw new BlInvalidActionException("Only the manager can delete couriers");

            s_dal.Courier.Delete(courierId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Courier not found", ex);
        }
    }

    public void AddObserver(Action listObserver) =>
              CourierManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
            CourierManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
            CourierManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
            CourierManager.Observers.RemoveObserver(id, observer); //stage 5

}
