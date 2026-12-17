namespace BlackDeck.UI;

public class GuildWarLeagueWindowData : WindowData
{
	public ConfigEnums.GuildWarLeague League { get; }

	public bool ShowRules { get; }

	public GuildWarLeagueWindowData(ConfigEnums.GuildWarLeague league, bool showRules)
	{
	}
}
