namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerStatisticVersionsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string StatisticName; //Field offset: 0x20

	public GetPlayerStatisticVersionsRequest() { }

}

