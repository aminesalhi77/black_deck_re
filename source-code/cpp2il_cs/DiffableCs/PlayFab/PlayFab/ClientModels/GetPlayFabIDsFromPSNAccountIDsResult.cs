namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromPSNAccountIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PSNAccountPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromPSNAccountIDsResult() { }

}

