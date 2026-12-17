namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetMultiplayerServerLogsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string ServerId; //Field offset: 0x20

	public GetMultiplayerServerLogsRequest() { }

}

