

namespace DalApi;
using DO;

public interface ICourier
{
    void Create(ICourier item); //Creates new entity object in DAL
    ICourier? Read(int id); //Reads entity object by its ID 
    List<ICourier> ReadAll(); //stage 1 only, Reads all entity objects
    void Update(ICourier item); //Updates entity object
    void Delete(int id); //Deletes an object by its Id
    void DeleteAll(); //Delete all entity objects

}
