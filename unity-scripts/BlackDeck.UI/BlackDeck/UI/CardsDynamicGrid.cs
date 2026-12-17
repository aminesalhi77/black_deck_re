namespace BlackDeck.UI;

public class CardsDynamicGrid : DynamicGrid<CardUI, ICardBase>
{
	public bool IsUnitTypeState { get; set; }

	public IDeckCard UpgradeDeckCard { get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<CardUI, ICardBase> CreateDynamicElement()
	{
		return null;
	}
}
