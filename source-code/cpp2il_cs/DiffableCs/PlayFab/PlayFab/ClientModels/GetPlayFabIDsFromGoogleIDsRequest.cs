namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGoogleIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> GoogleIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGoogleIDsRequest() { }

}

