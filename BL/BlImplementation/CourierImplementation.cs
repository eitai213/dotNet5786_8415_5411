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

    public string Login(int id, string? password = null) => CourierManager.Login(id, password);

    public IEnumerable<CourierInList> GetCouriers(int requesterId, bool? isActiveFilter = null, CourierSortField? sortBy = null) => CourierManager.GetCouriers(requesterId, isActiveFilter, sortBy);

    public Courier GetCourier(int requesterId, int courierId) => CourierManager.GetCourier(requesterId, courierId);

    public void UpdateCourier(int requesterId, Courier courier) => CourierManager.UpdateCourier(requesterId, courier);

    public void AddCourier(int requesterId, Courier courier) => CourierManager.AddCourier(requesterId, courier);

    public void DeleteCourier(int requesterId, int courierId) => CourierManager.DeleteCourier(requesterId, courierId); 

    public void AddObserver(Action listObserver) =>
              CourierManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
            CourierManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
            CourierManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
            CourierManager.Observers.RemoveObserver(id, observer); //stage 5
    public IEnumerable<CourierInList> SortCouriers(IEnumerable<CourierInList> couriers, CourierSortField sortField, bool descending = false) => CourierManager.SortCouriers(couriers,sortField,descending);

    public void ChangePassword(int courierId, string oldPassword, string newPassword)=> CourierManager.ChangePassword(courierId, oldPassword, newPassword);


}
