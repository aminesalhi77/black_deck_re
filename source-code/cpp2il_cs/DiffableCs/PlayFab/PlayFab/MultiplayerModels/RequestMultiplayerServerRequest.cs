namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class RequestMultiplayerServerRequest : PlayFabRequestCommon
{
	public BuildAliasParams BuildAliasParams; //Field offset: 0x18
	public string BuildId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public List<String> InitialPlayers; //Field offset: 0x30
	public List<String> PreferredRegions; //Field offset: 0x38
	public string SessionCookie; //Field offset: 0x40
	public string SessionId; //Field offset: 0x48

	public RequestMultiplayerServerRequest() { }

}

