namespace PlayFab.ClientModels;

public class GetPlayerStatisticVersionsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PlayerStatisticVersion> StatisticVersions; //Field offset: 0x20

	public GetPlayerStatisticVersionsResult() { }

}

