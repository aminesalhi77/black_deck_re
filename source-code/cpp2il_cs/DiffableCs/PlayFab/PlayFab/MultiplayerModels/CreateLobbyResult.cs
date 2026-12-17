namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateLobbyResult : PlayFabResultCommon
{
	public string ConnectionString; //Field offset: 0x20
	public string LobbyId; //Field offset: 0x28

	public CreateLobbyResult() { }

}

