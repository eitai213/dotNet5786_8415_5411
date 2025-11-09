using System.Runtime.Serialization;

namespace DO;
public record Order
{
    public Order(int id,Enum orderType, string? orderVerbalDscription,
                 string address, double latitude, double longitude,
                 string ordererFullName, string ordererPhoneNumber,
                 int? orderVolue, int? orderWeight, bool isFragile,
                 DateTime orderTimeStart)
    {
        Id = id;
        OrderType = orderType;
        OrderVerbalDscription = orderVerbalDscription;
        this.address = address;
        Latitude = latitude;
        Longitude = longitude;
        OrdererFullName = ordererFullName;
        OrdererPhoneNumber = ordererPhoneNumber;
        OrderVolue = orderVolue;
        OrderWeight = orderWeight;
        this.isFragile = isFragile;
        OrderTimeStart = orderTimeStart;
    }
    public int Id { get;  } = 0; // לא ניתן לשינוי

    public Enum OrderType { get; set; }

    public string? OrderVerbalDscription { get; set; } = null;


    public string address { get; set; } = "";


    public double Latitude { get; set; } = 0;

    public double Longitude { get; set; } = 0;

    public string OrdererFullName { get; set; } = "";

    public string OrdererPhoneNumber { get; set; } = "0000000000";


    public int? OrderVolue { get; set; } = null;


    public int? OrderWeight { get; set; } = null;


    public bool isFragile { get; set; } = false;

    public DateTime OrderTimeStart { get; set; } = DateTime.Now;
}