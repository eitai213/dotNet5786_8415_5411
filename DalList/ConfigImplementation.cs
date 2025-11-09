

namespace Dal;
using DalApi;
using DO;
internal class ConfigImplementation : IConfig
{
    	public DateTime Clock
	{
    	get => Config.Clock;
    		set => Config.Clock = value;
	}
	public int MaxRange
	{
		get => Config.MaxRange;
		set => Config.MaxRange = value;
	}
	public void Reset()
	{
    	Config.Reset();
	}

}
