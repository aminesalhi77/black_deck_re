namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromFacebookInstantGamesIdsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<FacebookInstantGamesPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromFacebookInstantGamesIdsResult() { }

}

