namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGoogleIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GooglePlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromGoogleIDsResult() { }

}

