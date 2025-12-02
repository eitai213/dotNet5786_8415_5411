using BlApi;
using BlImplementation.Helpers;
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
}
