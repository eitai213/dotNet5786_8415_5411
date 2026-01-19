namespace Dal;
using System;
using System.Runtime.CompilerServices;

public static class Config
{
    internal const int startOrderId = 1000;
    internal static int nextOrderId = startOrderId;
    internal static int NextOrderId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextOrderId++;
    }

    internal const int startDeliveryId = 10000;
    internal static int nextDeliveryId = startDeliveryId;
    internal static int NextDeliveryId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextDeliveryId++;
    }

    internal static DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = DateTime.Now;

    internal static int bossId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 1234;

    internal static string bossPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = "123";

    internal static string? companyAdress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = "jerusalem, 21 havad halumi street";

    internal static double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 31.76495100094258;

    internal static double? Longtitude // (איות preserved)
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 35.1901441;

    internal static double? MaxAirDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 800;

    internal static double AvrageCarSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 50;

    internal static double AvrageMCSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 45;

    internal static double AvrageBCSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 20;

    internal static double AvrageWalkSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = 10;

    internal static TimeSpan MaxTimeSupllyRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = TimeSpan.FromMinutes(60);

    internal static TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = TimeSpan.FromMinutes(45);

    internal static TimeSpan UnActiveTimeRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set;
    } = TimeSpan.FromDays(365); // should be 1 year



    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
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

        // כתובת/מיקום חברה
        companyAdress = "jerusalem, 21 havad halumi street";
        Latitude = 31.76495100094258;
        Longtitude = 35.1901441;     // (איות "Longitude" but kept your name)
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
