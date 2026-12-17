namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetLeaderboardAroundPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Int32> MaxResultsCount; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x30
	public string StatisticName; //Field offset: 0x38
	public Nullable<Int32> Version; //Field offset: 0x40

	public GetLeaderboardAroundPlayerRequest() { }

}

