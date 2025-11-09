namespace DO;

public record Delivery
{
    public int Id { get; } = 0;
    public int OrderId { get; } = 0;
    public int CourierId { get; } = 1;

    public Enum DeliveryType;
    public DateTime DeliveryStartTime = DateTime.Now;

    public double? ActualDistance { get; }

    public Enum? DeliveryFinalState;

    public DateTime DeliveryEndTime = DateTime.Now;

    public Delivery(
        int id = 0,
        int orderId = 0,
        int courierId = 1,
        Enum? deliveryType = null,
        DateTime? deliveryStartTime = null,
        double? actualDistance = null,
        Enum? deliveryFinalState = null,
        DateTime? deliveryEndTime = null)
    {
        Id = id;
        OrderId = orderId;
        CourierId = courierId;

        // DeliveryType is declared as non-nullable `Enum` in the type; use null-forgiving to match the existing member.
        DeliveryType = deliveryType!;

        DeliveryStartTime = deliveryStartTime ?? DateTime.Now;
        ActualDistance = actualDistance;
        DeliveryFinalState = deliveryFinalState;
        DeliveryEndTime = deliveryEndTime ?? DateTime.Now;
    }
}
