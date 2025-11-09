

namespace DalApi;

public interface IConfig
{

    public DateTime Clock { get; set; }
    public int MaxRange { get; set; }
    public DateTime Clock { get; set; }
    public int MangerId { get; set; }
    public string MangerPassword { get; set; }
    public string? CompanyFullyAdress { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? MaxAirDistanceForDelivery { get; set; }
    public double AvrageCarSpeed { get; set; }
    public double AvrageMCSpeed { get; set; }
    public double AvrageBCSpeed { get; set; }
    public double AvrageWalkSpeed { get; set; }
    public TimeSpan MaxTimeSupllyRange { get; set;}
    public TimeSpan RiskRange { get; set;}
    public TimeSpan UnActiveTimeRange { get; set;}

}
