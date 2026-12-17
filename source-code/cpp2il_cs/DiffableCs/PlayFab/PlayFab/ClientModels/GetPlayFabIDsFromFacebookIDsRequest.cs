namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromFacebookIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> FacebookIDs; //Field offset: 0x18

	public GetPlayFabIDsFromFacebookIDsRequest() { }

}

