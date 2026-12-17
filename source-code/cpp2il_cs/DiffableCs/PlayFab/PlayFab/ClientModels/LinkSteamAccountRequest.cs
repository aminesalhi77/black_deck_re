namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkSteamAccountRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> ForceLink; //Field offset: 0x20
	public string SteamTicket; //Field offset: 0x28

	public LinkSteamAccountRequest() { }

}

