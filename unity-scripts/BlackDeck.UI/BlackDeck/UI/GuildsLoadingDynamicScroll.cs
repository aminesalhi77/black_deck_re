namespace BlackDeck.UI;

public class GuildsLoadingDynamicScroll : BaseLoadingDynamicScroll<GuildPanelDynamicGrid, GuildPanel, GuildPanelDynamic>
{
	protected override GuildPanelDynamic CreateLoadingElement(bool isNext)
	{
		return null;
	}
}
