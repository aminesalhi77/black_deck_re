namespace PlayFab.ClientModels;

public class GameServerRegionsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<RegionInfo> Regions; //Field offset: 0x20

	public GameServerRegionsResult() { }

}

