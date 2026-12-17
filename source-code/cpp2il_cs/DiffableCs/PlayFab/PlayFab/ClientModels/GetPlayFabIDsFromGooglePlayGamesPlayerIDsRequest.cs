namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> GooglePlayGamesPlayerIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest() { }

}

