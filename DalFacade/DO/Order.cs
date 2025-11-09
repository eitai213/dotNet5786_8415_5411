
using System.Runtime.Serialization;

namespace DO;
/// <summary>

public record Order
{
    int Id { get; } = 000000000;
    enum OrderType;
    string? OrderVerbalDscription { get; set; } = null;
    string address { get; set; } = "";
    double Latitude { get; } = 0;
    double Longitude { get; } = 0;

    string OrdererFullName { get; set; } = "";
    string OrdererPhoneNumber { get; set; } = "0000000000";
    int? OrderVolue { get; set; } = null;
    int? OrderWeight { get; set; } = null;

    bool isFragile { get; set; }=false;

    DateTime OrderTimeStart { get; set; }= DateTime.Now;




}
