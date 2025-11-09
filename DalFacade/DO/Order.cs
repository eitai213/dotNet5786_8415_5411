using System.Runtime.Serialization;

namespace DO;
/// <summary>
/// 
/// </summary>
public record Order
{
    public int Id { get; } = 0;

    public Enum OrderType { get; set; }

    bool isFragile { get; set; }=false;

    DateTime OrderTimeStart { get; set; }= DateTime.Now;
}

