using System.Collections.Generic;

namespace BlackDeck;

public class DataEventOfferPurchased : IDataEventOfferPurchased, IDataEventBase, IEventBase
{
	public string OfferId { get; }

	public IReadOnlyList<IDataModelItem> Rewards { get; }

	public DataEventOfferPurchased(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}
}
