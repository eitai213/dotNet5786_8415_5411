using System.Runtime.Serialization;

namespace DO;
/// <summary>
/// Represents a single order in the data objects (DO) layer.
/// </summary>
/// <remarks>
/// This record models the minimal persisted information for a delivery order:
/// - Identifier is readonly and assigned at construction.
/// - Contains order type, optional verbal description, delivery address and coordinates,
///   customer contact details, approximate weight, and the time the order was placed.
/// </remarks>
public record Order
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Order"/> record with default values.
    /// </summary>
    /// <remarks>
    /// Defaults:
    /// - <see cref="Id"/> = 0
    /// - <see cref="OrderType"/> = <see cref="BurgerOrderType.doublePatty"/>
    /// - <see cref="OrderVerbalDscription"/> = null
    /// - <see cref="address"/> = empty string
    /// - <see cref="Latitude"/> / <see cref="Longitude"/> = 0
    /// - <see cref="OrdererFullName"/> = empty string
    /// - <see cref="OrdererPhoneNumber"/> = "0000000000"
    /// - <see cref="OrderWeight"/> = null
    /// - <see cref="OrderTimeStart"/> = DateTime.Now
    /// </remarks>
    public Order( )
    {
        Id = 0;
        OrderType = BurgerOrderType.doublePatty;
        OrderVerbalDscription = null;
        this.address = "";
        Latitude = 0;
        Longitude = 0;
        OrdererFullName = "";
        OrdererPhoneNumber = "";
        OrderWeight = 0;
        OrderTimeStart = DateTime.Now;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Order"/> record with the provided values.
    /// </summary>
    /// <param name="id">Unique identifier for the order. This property is read-only after construction.</param>
    /// <param name="orderType">Type of the burger order (<see cref="BurgerOrderType"/>).</param>
    /// <param name="orderVerbalDscription">Optional free-text description of the order.</param>
    /// <param name="address">Delivery address string.</param>
    /// <param name="latitude">Geographical latitude of the delivery location.</param>
    /// <param name="longitude">Geographical longitude of the delivery location.</param>
    /// <param name="ordererFullName">Full name of the person who placed the order.</param>
    /// <param name="ordererPhoneNumber">Contact phone number for the orderer.</param>
    /// <param name="orderWeight">Approximate weight of the order in kilograms (nullable).</param>
    /// <param name="orderTimeStart">Timestamp when the order was placed/started.</param>
    public Order(int id, BurgerOrderType orderType, string? orderVerbalDscription,
                 string address, double latitude, double longitude,
                 string ordererFullName, string ordererPhoneNumber, double? orderWeight, 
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
        OrderWeight = orderWeight;
        OrderTimeStart = orderTimeStart;
    }

    /// <summary>
    /// Gets the unique identifier of the order. Immutable after construction.
    /// </summary>
    public int Id { get;  } = 0; // לא ניתן לשינוי

    /// <summary>
    /// Gets or sets the order type (see <see cref="BurgerOrderType"/>).
    /// </summary>
    public BurgerOrderType OrderType { get; set; }  

    /// <summary>
    /// Gets or sets an optional verbal description of the order.
    /// </summary>
    public string? OrderVerbalDscription { get; set; } = null;

    /// <summary>
    /// Gets or sets the delivery address as a string.
    /// Note: property name intentionally uses a lowercase identifier to match existing persistence logic.
    /// </summary>
    public string address { get; set; } = "";

    /// <summary>
    /// Gets or sets the delivery latitude coordinate (decimal degrees).
    /// </summary>
    public double Latitude { get; set; } = 0;

    /// <summary>
    /// Gets or sets the delivery longitude coordinate (decimal degrees).
    /// </summary>
    public double Longitude { get; set; } = 0;

    /// <summary>
    /// Gets or sets the full name of the orderer.
    /// </summary>
    public string OrdererFullName { get; set; } = "";

    /// <summary>
    /// Gets or sets the phone number of the orderer.
    /// </summary>
    public string OrdererPhoneNumber { get; set; } = "0000000000";

    /// <summary>
    /// Gets or sets an optional approximate weight for the order in kilograms.
    /// </summary>
    public double? OrderWeight { get; set; } = null;

    /// <summary>
    /// Gets or sets the time when the order was started or placed.
    /// </summary>
    public DateTime OrderTimeStart { get; set; } = DateTime.Now;
}