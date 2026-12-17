namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromNintendoSwitchDeviceIdsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<NintendoSwitchPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromNintendoSwitchDeviceIdsResult() { }

}

