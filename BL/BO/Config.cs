using Helpers;

namespace BO;

/// <summary>
/// מחלקה המכילה נתוני תצורה (Configuration) של המערכת
/// הנתונים נחשפים לשכבת התצוגה (PL) לצורך צפייה ועדכון על ידי מנהל המערכת
/// </summary>
public class Config
{
    // --- פרטי מנהל ---
    public int BossId { get; set; }
    public string BossPassword { get; set; }

    // --- נתוני מיקום החברה ---
    public string? CompanyAddress { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; } 
    public double? MaxAirDistance { get; set; }

    // --- נתוני מהירות ממוצעת (קמ"ש) ---
    public double AverageCarSpeed { get; set; }
    public double AverageMCSpeed { get; set; } // אופנוע
    public double AverageBCSpeed { get; set; } // אופניים
    public double AverageWalkSpeed { get; set; } // הליכה

    // --- טווחי זמנים (TimeSpan) ---
    /// <summary>
    /// טווח זמן אספקה מירבי מובטח
    /// </summary>
    public TimeSpan MaxTimeSupplyRange { get; set; }

    /// <summary>
    /// טווח זמן שנחשב כ"סיכון" לאיחור
    /// </summary>
    public TimeSpan RiskRange { get; set; }

    /// <summary>
    /// טווח זמן שבו שליח נחשב כלא פעיל
    /// </summary>
    public TimeSpan UnActiveTimeRange { get; set; }

    public override string ToString() => this.ToStringProperty();

   
}