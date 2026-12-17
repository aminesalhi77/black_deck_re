namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlinkOpenIdConnectRequest : PlayFabRequestCommon
{
	public string ConnectionId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public UnlinkOpenIdConnectRequest() { }

}

