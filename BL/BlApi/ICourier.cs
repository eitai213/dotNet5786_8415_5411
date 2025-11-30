namespace BlApi;

public interface ICourier
{
    void Create(BO.Courier courier);
    BO.Courier? Read(int id);
    IEnumerable<BO.CourierInList> ReadAll(Func<BO.CourierInList, bool>? filter = null);
    void Update(BO.Courier courier);
    void Delete(int id);
}
