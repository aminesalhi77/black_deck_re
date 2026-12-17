namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetLeaderboardAroundCharacterRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Nullable<Int32> MaxResultsCount; //Field offset: 0x20
	public string StatisticName; //Field offset: 0x28

	public GetLeaderboardAroundCharacterRequest() { }

}

