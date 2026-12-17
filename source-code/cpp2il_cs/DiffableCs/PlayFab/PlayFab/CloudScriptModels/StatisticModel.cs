namespace PlayFab.CloudScriptModels;

public class StatisticModel : PlayFabBaseModel
{
	[Nullable(1)]
	public string Name; //Field offset: 0x10
	public int Value; //Field offset: 0x18
	public int Version; //Field offset: 0x1C

	public StatisticModel() { }

}

