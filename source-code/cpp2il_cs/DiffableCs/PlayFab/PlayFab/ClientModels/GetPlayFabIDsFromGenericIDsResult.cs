namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGenericIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GenericPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromGenericIDsResult() { }

}

