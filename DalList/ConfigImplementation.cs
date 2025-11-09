using DalApi; // נדרש כדי לרשת מהממשק IConfig
using System;  // נדרש עבור DateTime, TimeSpan, ו-string?

namespace Dal;

internal class ConfigImplementation : IConfig
{
    // שעון המערכת
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    // פרטי מנהל
    public int bossId
    {
        get => Config.bossId;
        set => Config.bossId = value;
    }

    public string bossPassword
    {
        get => Config.bossPassword;
        set => Config.bossPassword = value;
    }

    // כתובת/מיקום חברה
    public string? companyAdress
    {
        get => Config.companyAdress;
        set => Config.companyAdress = value;
    }

    public double? Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }

    // (בכוונה משתמש באיות שלך: Longtitude)
    public double? Longtitude
    {
        get => Config.Longtitude;
        set => Config.Longtitude = value;
    }

    public double? MaxAirDistance
    {
        get => Config.MaxAirDistance;
        set => Config.MaxAirDistance = value;
    }

    // מהירויות ממוצעות
    public double AvrageCarSpeed
    {
        get => Config.AvrageCarSpeed;
        set => Config.AvrageCarSpeed = value;
    }

    public double AvrageMCSpeed
    {
        get => Config.AvrageMCSpeed;
        set => Config.AvrageMCSpeed = value;
    }

    public double AvrageBCSpeed
    {
        get => Config.AvrageBCSpeed;
        set => Config.AvrageBCSpeed = value;
    }

    public double AvrageWalkSpeed
    {
        get => Config.AvrageWalkSpeed;
        set => Config.AvrageWalkSpeed = value;
    }

    // טווחי זמן
    public TimeSpan MaxTimeSupllyRange
    {
        get => Config.MaxTimeSupllyRange;
        set => Config.MaxTimeSupllyRange = value;
    }

    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }

    public TimeSpan UnActiveTimeRange
    {
        get => Config.UnActiveTimeRange;
        set => Config.UnActiveTimeRange = value;
    }

    // מתודת איפוס
    public void Reset()
    {
        // קורא למתודה הסטטית התואמת
        Config.Reset();
    }
}