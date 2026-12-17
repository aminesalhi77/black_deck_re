namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlinkTwitchAccountRequest : PlayFabRequestCommon
{
	public string AccessToken; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public UnlinkTwitchAccountRequest() { }

}

