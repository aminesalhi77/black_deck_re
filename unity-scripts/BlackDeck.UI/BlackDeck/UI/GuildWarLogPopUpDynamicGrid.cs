namespace BlackDeck.UI;

public sealed class GuildWarLogPopUpDynamicGrid : DynamicGrid<GuildWarLogPanel, GuildWarLogPopUpDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<GuildWarLogPanel, GuildWarLogPopUpDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
