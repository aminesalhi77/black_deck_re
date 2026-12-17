namespace PlayFab.MultiplayerModels;

public class GetLobbyResult : PlayFabResultCommon
{
	[Nullable(1)]
	public Lobby Lobby; //Field offset: 0x20

	public GetLobbyResult() { }

}

