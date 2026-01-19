namespace BlApi;

/// <summary>
/// ממשק שירות לוגי עבור ניהול המערכת.
/// כולל פעולות על בסיס הנתונים, שעון המערכת ומשתני התצורה.
/// </summary>
public interface IAdmin
{
    /// <summary>
    /// מאפס את בסיס הנתונים (כולל תצורה ורשימות ישויות).
    /// </summary>
    void ResetDB();

    /// <summary>
    /// מאתחל את בסיס הנתונים בערכים התחלתיים (לאחר איפוס).
    /// </summary>
    void InitializeDB();

    /// <summary>
    /// מחזירה את השעה הנוכחית של שעון המערכת (שעון פנימי של המערכת).
    /// </summary>
    /// <returns>זמן נוכחי מטיפוס DateTime.</returns>
    DateTime GetClock();

    /// <summary>
    /// מקדמת את שעון המערכת ביחידת הזמן הרצויה (דקה, שעה, יום, וכו’).
    /// </summary>
    /// <param name="unit">יחידת הזמן לקידום (BO.TimeUnit).</param>
    void ForwardClock(BO.TimeUnit unit);

    /// <summary>
    /// מחזירה את ערכי משתני התצורה של המערכת.
    /// </summary>
    /// <returns>אובייקט BO.Config המכיל את משתני התצורה הנוכחיים.</returns>
    BO.Config GetConfig();

    /// <summary>
    /// מעדכנת את ערכי משתני התצורה של המערכת.
    /// </summary>
    /// <param name="config">אובייקט BO.Config עם ערכים חדשים לעדכון.</param>
    void SetConfig(BO.Config config);


    void startSimulator(int interval); //stage 7
    void stopSimulator(); //stage 7


    #region Stage 5
    void AddConfigObserver(Action configObserver);
    void RemoveConfigObserver(Action configObserver);
    void AddClockObserver(Action clockObserver);
    void RemoveClockObserver(Action clockObserver);
    #endregion Stage 5


}
