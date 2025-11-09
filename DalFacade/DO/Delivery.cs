
namespace DO;

public record Delivery
{
    int Id { get; } = 0;
    int OrderId { get; } = 0;
    int CourierId { get; } = 1;

    Enum DeliveryType;
    DateTime DeliveryStartTime = DateTime.Now;

    double? ActualDistance { get; }

    Enum? DeliveryFinalState;

    DateTime DeliveryEndTime= DateTime.Now;





}
