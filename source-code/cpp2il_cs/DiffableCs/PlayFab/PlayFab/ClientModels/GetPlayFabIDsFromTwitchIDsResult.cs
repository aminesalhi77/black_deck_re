namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromTwitchIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<TwitchPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromTwitchIDsResult() { }

}

