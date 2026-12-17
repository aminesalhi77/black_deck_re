namespace PlayFab.MultiplayerModels;

public class GetRemoteLoginEndpointResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string IPV4Address; //Field offset: 0x20
	public int Port; //Field offset: 0x28

	public GetRemoteLoginEndpointResponse() { }

}

