

namespace DO;

/// <summary>
/// remainder to change it to "internal"
/// </summary>
/// 
public record Courier
{
    int Id { get; } = 0;
    string Name { get; set; } = "";
    string PhoneNumber { get; set; } = "" ;
    string Email { get; set; } = "";
    string Password { get; set; } = "" ;
    bool IsActive { get; set; } = false;
    double? MaximumDistanceToDelivery { get; set; } = null;
    Enum OrderType;
    DateTime StartTimeOfWork;
}
