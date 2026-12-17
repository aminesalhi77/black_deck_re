namespace PlayFab.ClientModels;

public class GetLeaderboardForUsersCharactersRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string StatisticName; //Field offset: 0x18

	public GetLeaderboardForUsersCharactersRequest() { }

}

