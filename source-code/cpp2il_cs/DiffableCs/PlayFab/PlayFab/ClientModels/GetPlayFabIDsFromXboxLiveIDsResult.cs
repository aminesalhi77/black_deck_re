namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromXboxLiveIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<XboxLiveAccountPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromXboxLiveIDsResult() { }

}

