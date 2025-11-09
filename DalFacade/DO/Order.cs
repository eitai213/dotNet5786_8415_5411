
using System.Runtime.Serialization;

namespace DO;
/// <summary>
/// remainder to change it to "internal"
/// </summary>
public record Order
{
    int Id { get; } = 0;
    Enum OrderType;
    string? OrderDiscription { get; set; } = null;
    string FullAdress { get; set; } = "";
    double Latitude;
    double Longitude;
    string FullNameOfClient { get; set; } = "";
    string PhoneNumberOfClient { get; set; } = "";
    DateTime TimeOfOpenOrder;
}
