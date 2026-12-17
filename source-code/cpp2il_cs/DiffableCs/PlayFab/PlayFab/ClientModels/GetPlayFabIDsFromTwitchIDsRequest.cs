namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromTwitchIDsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> TwitchIds; //Field offset: 0x18

	public GetPlayFabIDsFromTwitchIDsRequest() { }

}

