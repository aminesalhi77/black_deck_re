namespace BlackDeck.UI;

public class OfferDynamicGrid : DynamicGrid<OfferDynamicPanel, OfferDynamic>
{
	public DataTypes.SourceType Source { get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<OfferDynamicPanel, OfferDynamic> CreateDynamicElement()
	{
		return null;
	}
}
