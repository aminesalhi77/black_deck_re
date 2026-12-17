namespace PlayFab.ClientModels;

public class CurrentGamesResult : PlayFabResultCommon
{
	public int GameCount; //Field offset: 0x20
	[Nullable(1)]
	public List<GameInfo> Games; //Field offset: 0x28
	public int PlayerCount; //Field offset: 0x30

	public CurrentGamesResult() { }

}

