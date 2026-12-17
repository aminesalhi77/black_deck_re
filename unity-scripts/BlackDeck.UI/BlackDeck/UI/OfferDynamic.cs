namespace BlackDeck.UI;

public class OfferDynamic : ICustomCellSize
{
	public IDataOfferActive Offer { get; }

	public float CellSize { get; }

	public OfferDynamic(IDataOfferActive offer, OfferDynamicPanel offerPanel, DataTypes.SourceType source)
	{
	}
}
