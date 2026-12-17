namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromSteamIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> SteamStringIDs; //Field offset: 0x18

	public GetPlayFabIDsFromSteamIDsRequest() { }

}

