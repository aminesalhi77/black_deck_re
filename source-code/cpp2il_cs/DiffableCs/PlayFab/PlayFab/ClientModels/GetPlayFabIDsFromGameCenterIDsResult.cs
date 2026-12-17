namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGameCenterIDsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GameCenterPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromGameCenterIDsResult() { }

}

