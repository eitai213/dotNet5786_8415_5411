
using System.Numerics;

namespace DO;

/// <summary>
/// remainder to change it to "internal"
/// </summary>
/// 
public record Courier : IEquatable<Courier>
{
    public int Id { get; } = 0;
    public string Name { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public bool IsActive { get; set; } =false;
    public double? MaximumDistanceToDelivery { get; set; } = null;
    public TransportType OrderType;
    public DateTime StartTimeOfWork;
    public Courier(int id, string name, string phone, string email, string password,
                   bool isActive, double? maxDistance,
                    DateTime startTime, TransportType OrderTypeVehcile)
    {
        Id = id;
        Name = name;
        PhoneNumber = phone;
        Email = email;
        Password = password;
        IsActive = isActive;
        MaximumDistanceToDelivery = maxDistance;
        StartTimeOfWork = startTime;
        OrderType = OrderTypeVehcile;
    }
}