namespace BlackDeck.UI;

public class DeckPreBattleDynamicGrid : DynamicGrid<DeckPanel, DeckDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<DeckPanel, DeckDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
