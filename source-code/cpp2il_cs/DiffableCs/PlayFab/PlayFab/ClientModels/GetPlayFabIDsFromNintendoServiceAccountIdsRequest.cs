namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromNintendoServiceAccountIdsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> NintendoAccountIds; //Field offset: 0x18

	public GetPlayFabIDsFromNintendoServiceAccountIdsRequest() { }

}

