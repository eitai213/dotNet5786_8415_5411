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

    public void startSimulator(int interval) => AdminManager.startSimulator(interval); //stage 7

    public void stopSimulator() => AdminManager.stopSimulator(); //stage 7



    #region Stage 5
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;

    // Implement the capitalized methods to avoid NotImplementedException
    public void StartSimulator(int interval)
    {
        // delegate to the working implementation
        AdminManager.startSimulator(interval);
    }

    public void StopSimulator()
    {
        // delegate to the working implementation
        AdminManager.stopSimulator();
    }
    #endregion Stage 5
}
