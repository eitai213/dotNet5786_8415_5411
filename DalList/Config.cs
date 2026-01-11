

namespace Dal;

/// <summary>
/// 
/// </summary>
public static class Config
{
    internal const int startOrderId = 1000;
    internal static int nextOrderId = startOrderId;
    internal static int NextOrderId { get => nextOrderId++; }

    internal const int startDeliveryId = 10000;
    internal static int nextDeliveryId = startDeliveryId;
    internal static int NextDeliveryId { get => nextDeliveryId++; }
    internal static DateTime Clock { get; set; } = DateTime.Now;

    internal static int bossId { get; set; } = 1234;
    internal static string bossPassword { get; set; } = "123";

    internal static string? companyAdress { get; set; } = "jerusalem, 21 havad halumi street";
    internal static double? Latitude { get; set; } = 31.76495100094258;
    internal static double? Longtitude { get; set; } = 35.1901441;
    internal static double? MaxAirDistance { get; set; } = 800;
    internal static double AvrageCarSpeed { get; set; } = 50; 
    internal static double AvrageMCSpeed { get; set; } = 45; 
    internal static double AvrageBCSpeed { get; set; } = 20; 
    internal static double AvrageWalkSpeed { get; set; } = 10;
    internal static TimeSpan MaxTimeSupllyRange { get; set; } =TimeSpan.FromMinutes(60);
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.FromMinutes(45);
    internal static TimeSpan UnActiveTimeRange { get; set; } = TimeSpan.FromDays(365); //should be 1 year
    internal static void Reset()
    {
        // מזהים רצים
        nextOrderId = startOrderId;
        nextDeliveryId = startDeliveryId;

        // זמן לוגי (אפשר לשקול UtcNow אם מתאים)
        Clock = DateTime.Now;

        // פרטי מנהל
        bossId = 111111111;
        bossPassword = "";

        // מזהי לא רץ|

    // כתובת/מיקום חברה
    companyAdress = "jerusalem, 21 havad halumi street";
        Latitude = 31.76495100094258;
        Longtitude = 35.1901441;     // (איות "Longitude" אבל משאיר לפי השם אצלך)
        MaxAirDistance = 800;

        // מהירויות ממוצעות
        AvrageCarSpeed = 50;
        AvrageMCSpeed = 45;
        AvrageBCSpeed = 20;
        AvrageWalkSpeed = 10;

        // טווחי זמן
        MaxTimeSupllyRange = TimeSpan.FromMinutes(60);
        RiskRange = TimeSpan.FromMinutes(90);
        UnActiveTimeRange = TimeSpan.FromDays(365);
    }


}
