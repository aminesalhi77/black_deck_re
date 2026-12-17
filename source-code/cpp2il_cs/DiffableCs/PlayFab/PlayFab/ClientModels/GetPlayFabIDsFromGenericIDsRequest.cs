namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGenericIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<GenericServiceId> GenericIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGenericIDsRequest() { }

}

