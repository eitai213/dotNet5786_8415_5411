using System.Numerics;
using System.Xml.Linq;

namespace DO;

/// <summary>
/// Represents a delivery courier (person who performs deliveries).
/// Contains identity and operational properties used by DAL and higher layers.
/// תיעוד: שדה המייצג שליח עם נתוני זיהוי ותפעול.
/// </summary>
/// <remarks>
/// Remainder: consider changing this type visibility to <c>internal</c> if it should not be exposed outside the assembly.
/// </remarks>
public record Courier : IEquatable<Courier>
{
    /// <summary>
    /// Natural key (read-only) that uniquely identifies the courier.
    /// מפתח טבעי (ללא Setter) לזיהוי שליח.
    /// </summary>
    public int Id { get; } = 0;

    /// <summary>
    /// Courier's full name.
    /// שם מלא של השליח.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Courier's phone number (string to preserve formatting).
    /// מספר טלפון של השליח (מחרוזת לשמירת פורמט).
    /// </summary>
    public string PhoneNumber { get; set; } = "";

    /// <summary>
    /// Courier's email address.
    /// כתובת אימייל של השליח.
    /// </summary>
    public string Email { get; set; } = "";

    /// <summary>
    /// Courier's password (stored here for demo purposes; handle securely in production).
    /// סיסמת השליח (למטרות הדגמה; יש לנקוט באמצעי אבטחה בפרודקשן).
    /// </summary>
    public string Password { get; set; } = "";

    /// <summary>
    /// Whether the courier is currently active and available for deliveries.
    /// האם השליח פעיל וזמין למשלוחים.
    /// </summary>
    public bool IsActive { get; set; } = false;

    /// <summary>
    /// Maximum allowed delivery distance for this courier in kilometers (nullable).
    /// מרחק מקסימלי למשלוח בקילומטרים (nullable).
    /// </summary>
    public double? MaximumDistanceToDelivery { get; set; } = null;

    /// <summary>
    /// Courier's transport/vehicle type (public field).
    /// סוג כלי ההובלה של השליח (שדה ציבורי).
    /// </summary>
    public TransportType OrderType;

    /// <summary>
    /// The start time of the courier's workday.
    /// זמן תחילת עבודת השליח.
    /// </summary>
    public DateTime StartTimeOfWork;

    /// <summary>
    /// Parameterless constructor — initializes default values.
    /// בונה ללא פרמטרים - מאתחל ערכים ברירת מחדל.
    /// </summary>
    public Courier()
    {
        Id = 0;
        Name = "";
        PhoneNumber = "";
        Email = "";
        Password = "";
        IsActive = false;
        MaximumDistanceToDelivery = 0;
        StartTimeOfWork = DateTime.Now;
        OrderType = TransportType.Car;
    }

    /// <summary>
    /// Creates a courier with the specified values.
    /// יוצר שליח עם הערכים שניתנו.
    /// </summary>
    /// <param name="id">Natural key (Id) for the courier. מפתח השליח.</param>
    /// <param name="name">Full name. שם מלא.</param>
    /// <param name="phone">Phone number. טלפון.</param>
    /// <param name="email">Email address. אימייל.</param>
    /// <param name="password">Password (handle securely in real apps). סיסמא.</param>
    /// <param name="isActive">Active flag. אם פעיל.</param>
    /// <param name="maxDistance">Maximum delivery distance (nullable). מרחק מקסימלי (nullable).</param>
    /// <param name="startTime">Start time of work. תחילת עבודה.</param>
    /// <param name="OrderTypeVehcile">Transport type (vehicle). סוג רכב/הובלה.</param>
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