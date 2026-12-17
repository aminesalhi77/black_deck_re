using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventOfferPurchased : IDataEventBase, IEventBase
{
	string OfferId { get; }

	IReadOnlyList<IDataModelItem> Rewards { get; }
}
