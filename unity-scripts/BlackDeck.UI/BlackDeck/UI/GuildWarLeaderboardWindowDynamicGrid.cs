namespace BlackDeck.UI;

public class GuildWarLeaderboardWindowDynamicGrid : DynamicGrid<GuildWarLeaderboardItem, GuildWarLeaderboardWindowDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<GuildWarLeaderboardItem, GuildWarLeaderboardWindowDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
