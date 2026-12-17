namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdatePlayerStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<StatisticUpdate> Statistics; //Field offset: 0x20

	public UpdatePlayerStatisticsRequest() { }

}

