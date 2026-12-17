namespace BlackDeck.UI;

public class GuildWarChampionsPopUpDynamicGrid : DynamicGrid<GuildWarChampionUserPanel, GuildWarChampionsPopUpDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<GuildWarChampionUserPanel, GuildWarChampionsPopUpDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
