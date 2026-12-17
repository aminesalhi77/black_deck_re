namespace PlayFab.ClientModels;

public class GetCharacterLeaderboardRequest : PlayFabRequestCommon
{
	public Nullable<Int32> MaxResultsCount; //Field offset: 0x18
	public int StartPosition; //Field offset: 0x20
	[Nullable(1)]
	public string StatisticName; //Field offset: 0x28

	public GetCharacterLeaderboardRequest() { }

}

