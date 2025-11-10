using Dal;
using DalApi;
using DO;
namespace DalTest;

internal class Program
{

    private static ICourier? s_dalStudent = new CourierImplementation(); //stage 1
    private static IOrder? s_dalCourse = new OrderImplementation(); //stage 1
    private static IDelivery? s_dalLink = new DeliveryImplementation(); //stage 1
    private static IConfig? s_dalConfig = new ConfigImplementation(); //stage 1

    static void Main(string[] args)
    {

        MainOptions options;
        switch(options)
        {
            case MainOptions.Exit:
                break;
            case MainOptions.Coureir:
                
                break;
            case MainOptions.Order:
                break;
            case MainOptions.Delivery:
                break;
            case MainOptions.DoInitialization:
                break;
            case MainOptions.ShowDataSource:
                break;
            case MainOptions.Config:
                break;
            case MainOptions.ResetAll:
                break;

        }
    }

    private void CourierOptions()
    {

    }
    private void OrderOptions() 
    { 
    
    }
    private void DeliveryOptions()
    {
    }
}
