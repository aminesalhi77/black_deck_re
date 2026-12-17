namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromNintendoServiceAccountIdsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<NintendoServiceAccountPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromNintendoServiceAccountIdsResult() { }

}

