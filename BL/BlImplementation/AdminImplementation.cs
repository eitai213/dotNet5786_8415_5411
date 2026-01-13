using BlApi;
using Helpers;
using BO;

namespace BlImplementation;

internal class AdminImplementation : IAdmin
{
    public void ResetDB() => AdminManager.ResetDB();
    public void InitializeDB() => AdminManager.InitializeDB();
    public DateTime GetClock() => AdminManager.GetClock();
    public void ForwardClock(TimeUnit unit) => AdminManager.ForwardClock(unit);
    public Config GetConfig() => AdminManager.GetConfig();
    public void SetConfig(Config config) => AdminManager.SetConfig(config);

  



    #region Stage 5
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;
    #endregion Stage 5
}
