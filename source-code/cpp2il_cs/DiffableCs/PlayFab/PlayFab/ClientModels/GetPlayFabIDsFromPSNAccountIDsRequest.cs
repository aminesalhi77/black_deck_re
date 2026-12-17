namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromPSNAccountIDsRequest : PlayFabRequestCommon
{
	public Nullable<Int32> IssuerId; //Field offset: 0x18
	[Nullable(1)]
	public List<String> PSNAccountIDs; //Field offset: 0x20

	public GetPlayFabIDsFromPSNAccountIDsRequest() { }

}

