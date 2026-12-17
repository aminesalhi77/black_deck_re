namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteLobbyRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20

	public DeleteLobbyRequest() { }

}

