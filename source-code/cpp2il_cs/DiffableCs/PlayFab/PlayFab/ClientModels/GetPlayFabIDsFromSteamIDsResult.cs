namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromSteamIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<SteamPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromSteamIDsResult() { }

}

