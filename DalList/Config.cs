

namespace Dal;

/// <summary>
/// 
/// </summary>
internal static class Config
{
    internal static int CourierID { get; set; }
    internal const int startOrderId = 1000;
    internal static int nextOrderId = startOrderId;
    internal static int NextOrderId { get => nextOrderId++; }

    internal const int startDeliveryId = 10000;
    internal static int nextDeliveryId = startDeliveryId;
    internal static int NextDeliveryId { get => nextDeliveryId++; }
    internal static DateTime Clock { get; set; } = DateTime.Now;

    internal static int bossId { get; set; } = 111111111;
    internal static string bossPassword { get; set; } = "";

    internal static string? companyAdress { get; set; } = null;
    internal static double? Latitude { get; set; } = null;
    internal static double? Longtitude { get; set; } = null;
    internal static double? MaxAirDistance { get; set; } = null;
    internal static double AvrageCarSpeed { get; set; } = 50; 
    internal static double AvrageMCSpeed { get; set; } = 45; 
    internal static double AvrageBCSpeed { get; set; } = 20; 
    internal static double AvrageWalkSpeed { get; set; } = 10;
    internal static TimeSpan MaxTimeSupllyRange { get; set; } =TimeSpan.FromMinutes(60);
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.FromMinutes(90);
    internal static TimeSpan UnActiveTimeRange { get; set; } = TimeSpan.FromMinutes(30);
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
        CourierID = 0;


    // כתובת/מיקום חברה
    companyAdress = null;
        Latitude = null;
        Longtitude = null;     // (איות "Longitude" אבל משאיר לפי השם אצלך)
        MaxAirDistance = null;

        // מהירויות ממוצעות
        AvrageCarSpeed = 50;
        AvrageMCSpeed = 45;
        AvrageBCSpeed = 20;
        AvrageWalkSpeed = 10;

        // טווחי זמן
        MaxTimeSupllyRange = TimeSpan.FromMinutes(60);
        RiskRange = TimeSpan.FromMinutes(90);
        UnActiveTimeRange = TimeSpan.FromMinutes(30);
    }


}
