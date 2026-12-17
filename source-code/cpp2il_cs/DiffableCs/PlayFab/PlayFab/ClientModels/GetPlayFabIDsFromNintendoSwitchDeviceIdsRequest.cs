namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> NintendoSwitchDeviceIds; //Field offset: 0x18

	public GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest() { }

}

