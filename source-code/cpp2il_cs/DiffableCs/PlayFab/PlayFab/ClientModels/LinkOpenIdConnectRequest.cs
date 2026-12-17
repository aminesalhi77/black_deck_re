namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkOpenIdConnectRequest : PlayFabRequestCommon
{
	public string ConnectionId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<Boolean> ForceLink; //Field offset: 0x28
	public string IdToken; //Field offset: 0x30

	public LinkOpenIdConnectRequest() { }

}

