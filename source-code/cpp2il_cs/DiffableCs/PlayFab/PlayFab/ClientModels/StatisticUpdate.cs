namespace PlayFab.ClientModels;

public class StatisticUpdate : PlayFabBaseModel
{
	[Nullable(1)]
	public string StatisticName; //Field offset: 0x10
	public int Value; //Field offset: 0x18
	public Nullable<UInt32> Version; //Field offset: 0x1C

	public StatisticUpdate() { }

}

