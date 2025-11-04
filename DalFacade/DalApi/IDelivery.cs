
namespace DalApi;
using DO;


public interface IDelivery
{
    void Create(IDelivery item); //Creates new entity object in DAL
    IDelivery? Read(int id); //Reads entity object by its ID 
    List<IDelivery> ReadAll(); //stage 1 only, Reads all entity objects
    void Update(IDelivery item); //Updates entity object
    void Delete(int id); //Deletes an object by its Id
    void DeleteAll(); //Delete all entity objects

}
