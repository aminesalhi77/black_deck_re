namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromKongregateIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> KongregateIDs; //Field offset: 0x18

	public GetPlayFabIDsFromKongregateIDsRequest() { }

}

