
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
    public Enum OrderType;
    public DateTime StartTimeOfWork;
}