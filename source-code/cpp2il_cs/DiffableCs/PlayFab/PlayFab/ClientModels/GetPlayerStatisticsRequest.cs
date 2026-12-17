namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<String> StatisticNames; //Field offset: 0x20
	public List<StatisticNameVersion> StatisticNameVersions; //Field offset: 0x28

	public GetPlayerStatisticsRequest() { }

}

