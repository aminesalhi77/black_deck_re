namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromKongregateIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<KongregatePlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromKongregateIDsResult() { }

}

