namespace PlayFab.MultiplayerModels;

public class JoinLobbyResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string LobbyId; //Field offset: 0x20

	public JoinLobbyResult() { }

}

