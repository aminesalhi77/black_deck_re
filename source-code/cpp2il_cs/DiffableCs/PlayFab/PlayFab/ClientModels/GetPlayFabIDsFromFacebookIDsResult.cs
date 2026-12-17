namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromFacebookIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<FacebookPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromFacebookIDsResult() { }

}

