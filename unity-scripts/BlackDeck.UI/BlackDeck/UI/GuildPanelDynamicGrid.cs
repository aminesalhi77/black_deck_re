namespace BlackDeck.UI;

public class GuildPanelDynamicGrid : DynamicGrid<GuildPanel, GuildPanelDynamic>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<GuildPanel, GuildPanelDynamic> CreateDynamicElement()
	{
		return null;
	}
}
