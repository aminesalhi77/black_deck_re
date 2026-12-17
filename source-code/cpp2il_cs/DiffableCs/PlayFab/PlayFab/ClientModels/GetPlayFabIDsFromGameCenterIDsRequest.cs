namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGameCenterIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> GameCenterIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGameCenterIDsRequest() { }

}

