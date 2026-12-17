namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromFacebookInstantGamesIdsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> FacebookInstantGamesIds; //Field offset: 0x18

	public GetPlayFabIDsFromFacebookInstantGamesIdsRequest() { }

}

