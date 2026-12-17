namespace PlayFab.ClientModels;

public class StatisticNameVersion : PlayFabBaseModel
{
	[Nullable(1)]
	public string StatisticName; //Field offset: 0x10
	public uint Version; //Field offset: 0x18

	public StatisticNameVersion() { }

}

