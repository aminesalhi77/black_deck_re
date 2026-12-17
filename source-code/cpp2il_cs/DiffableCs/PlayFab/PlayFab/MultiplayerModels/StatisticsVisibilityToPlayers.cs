namespace PlayFab.MultiplayerModels;

public class StatisticsVisibilityToPlayers : PlayFabBaseModel
{
	public bool ShowNumberOfPlayersMatching; //Field offset: 0x10
	public bool ShowTimeToMatch; //Field offset: 0x11

	public StatisticsVisibilityToPlayers() { }

}

