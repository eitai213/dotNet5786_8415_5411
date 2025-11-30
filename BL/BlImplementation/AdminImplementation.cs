namespace BlImplementation;
using BlApi;
using Helpers;

internal class AdminImplementation : IAdmin
{
    public void ResetDB() => AdminManager.ResetDB();
    public void InitializeDB() => AdminManager.InitializeDB();
    public DateTime GetClock() => AdminManager.Now;

    public void ForwardClock(BO.TimeUnit unit) =>
        AdminManager.UpdateClock(unit switch
        {
            BO.TimeUnit.MINUTE => AdminManager.Now.AddMinutes(1),
            BO.TimeUnit.HOUR => AdminManager.Now.AddHours(1),
            BO.TimeUnit.DAY => AdminManager.Now.AddDays(1),
            _ => AdminManager.Now
        });

    public BO.Config GetConfig() => AdminManager.GetConfig();
    public void SetConfig(BO.Config configuration) => AdminManager.SetConfig(configuration);
}
