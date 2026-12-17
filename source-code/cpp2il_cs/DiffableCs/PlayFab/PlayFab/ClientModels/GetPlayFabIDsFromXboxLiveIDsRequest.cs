namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayFabIDsFromXboxLiveIDsRequest : PlayFabRequestCommon
{
	public string Sandbox; //Field offset: 0x18
	public List<String> XboxLiveAccountIDs; //Field offset: 0x20

	public GetPlayFabIDsFromXboxLiveIDsRequest() { }

}

