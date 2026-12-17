namespace BlackDeck.UI;

public class CheatAddOfferItemDynamicGrid : DynamicGrid<CheatAddOfferItem, IOfferConfig>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<CheatAddOfferItem, IOfferConfig> CreateDynamicElement()
	{
		return null;
	}
}
