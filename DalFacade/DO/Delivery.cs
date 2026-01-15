namespace DO;

/// <summary>
/// Represents a delivery attempt associated with an order and a courier in the DO layer.
/// </summary>
public record Delivery
{
    /// <summary>
    /// Gets the delivery identifier. Immutable after construction.
    /// </summary>
    public int Id { get; } = 0;

    /// <summary>
    /// Gets the related order identifier. Immutable after construction.
    /// </summary>
    public int OrderId { get; } = 0;

    /// <summary>
    /// Gets the courier identifier assigned to this delivery. Immutable after construction.
    /// Default is 1 when not provided.
    /// </summary>
    public int CourierId { get; } = 1;  



    /// <summary>
    /// The delivery type enum instance (nullable).
    /// </summary>
    /// <remarks>
    /// Stored as System.Enum here to allow multiple enum types; prefer using a concrete enum
    /// type if the domain has a single delivery-type enum (see <see cref="Enums.cs"/> if present).
    /// </remarks>
    public TransportType? DeliveryType;

    /// <summary>
    /// The timestamp when the delivery started. Mutable field.
    /// </summary>
    public DateTime DeliveryStartTime = DateTime.Now;

    /// <summary>
    /// Actual measured distance travelled for the delivery in kilometers/meters (nullable).
    /// </summary>
    public double? ActualDistance { get; }

    /// <summary>
    /// The final delivery state enum instance (nullable).
    /// </summary>
    /// <remarks>
    /// Stored as System.Enum; consider using a concrete enum type for better type-safety.
    /// </remarks>
    public OrderStatus? DeliveryFinalState;

    /// <summary>
    /// The timestamp when the delivery ended. Mutable field.
    /// </summary>
    /// <remarks>
    /// Allowed to be null — do <b>not</b> default to <see cref="DateTime.Now"/>.
    /// </remarks>
    public DateTime? DeliveryEndTime = null;

    /// <summary>
    /// Initializes a new instance of the <see cref="Delivery"/> record with default values.
    /// </summary>
    public Delivery()
    {
        Id = 0;
        OrderId = 0;
        CourierId = 0;
        this.DeliveryType = null;

        DeliveryStartTime = DateTime.Now;
        ActualDistance = 0;
        DeliveryFinalState = null;
        DeliveryEndTime = null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Delivery"/> record with the provided values.
    /// </summary>
    /// <param name="id">Delivery identifier (immutable after construction).</param>
    /// <param name="orderId">Related order identifier.</param>
    /// <param name="courierId">Assigned courier identifier.</param>
    /// <param name="deliveryType">Optional delivery type enum value.</param>
    /// <param name="deliveryStartTime">Optional delivery start time; if null the current time is used.</param>
    /// <param name="actualDistance">Optional actual distance covered for the delivery.</param>
    /// <param name="deliveryFinalState">Optional final delivery state enum value.</param>
    /// <param name="deliveryEndTime">Optional delivery end time; if null the current time is used.</param>
    public Delivery(
        int id = 0,
        int orderId = 0,
        int courierId = 1,
        TransportType? deliveryType = null,
        DateTime? deliveryStartTime = null,
        double? actualDistance = null,
        OrderStatus? deliveryFinalState = null,
        DateTime? deliveryEndTime = null)
    {
        Id = id;
        OrderId = orderId;
        CourierId = courierId;
        DeliveryType = deliveryType;

        DeliveryStartTime = deliveryStartTime ?? DateTime.Now;
        ActualDistance = actualDistance;
        DeliveryFinalState = deliveryFinalState;
        DeliveryEndTime = deliveryEndTime;
    }
}
