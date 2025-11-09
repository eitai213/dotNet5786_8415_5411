using System.Runtime.Serialization;

namespace DO;
/// <summary>
/// 
/// </summary>
public record Order
{
    public int Id { get; } = 0;

    public Enum OrderType { get; set; }

    public string? OrderVerbalDscription { get; set; } = null;
    public string address { get; set; } = "";
    public double Latitude { get; set; } = 0;
    public double Longitude { get; set; } = 0;

    public string OrdererFullName { get; set; } = "";
    public string OrdererPhoneNumber { get; set; } = "0000000000";

    public int? OrderVolume { get; set; } = null;
    public int? OrderWeight { get; set; } = null;

    public bool isFragile { get; set; } = false;

    public DateTime OrderTimeStart { get; set; } = DateTime.Now;
    public Order(int id)
    {
        this.Id = id;
    }
}

