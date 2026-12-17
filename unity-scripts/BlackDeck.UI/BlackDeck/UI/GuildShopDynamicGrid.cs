namespace BlackDeck.UI;

public sealed class GuildShopDynamicGrid : DynamicGrid<GuildShopElement, GuildShopDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<GuildShopElement, GuildShopDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
