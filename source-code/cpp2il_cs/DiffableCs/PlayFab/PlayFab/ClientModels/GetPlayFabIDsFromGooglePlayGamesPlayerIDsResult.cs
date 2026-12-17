namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GooglePlayGamesPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult() { }

}

