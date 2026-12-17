namespace PlayFab.ClientModels;

public class GetPlayerStatisticsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<StatisticValue> Statistics; //Field offset: 0x20

	public GetPlayerStatisticsResult() { }

}

