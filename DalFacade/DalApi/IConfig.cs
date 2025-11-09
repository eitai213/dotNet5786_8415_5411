using System;

namespace DalApi;

public interface IConfig
{
    // שעון המערכת
    public DateTime Clock { get; set; }

    // פרטי מנהל
    public int bossId { get; set; }
    public string bossPassword { get; set; }

    // כתובת/מיקום חברה
    public string? companyAdress { get; set; }
    public double? Latitude { get; set; }
    public double? Longtitude { get; set; } // שים לב לאיות, אם תתקן בקוד תקן גם פה
    public double? MaxAirDistance { get; set; }

    // מהירויות ממוצעות
    public double AvrageCarSpeed { get; set; }
    public double AvrageMCSpeed { get; set; }
    public double AvrageBCSpeed { get; set; }
    public double AvrageWalkSpeed { get; set; }

    // טווחי זמן
    public TimeSpan MaxTimeSupllyRange { get; set; }
    public TimeSpan RiskRange { get; set; }
    public TimeSpan UnActiveTimeRange { get; set; }

    // מתודת איפוס
    public void Reset();
}