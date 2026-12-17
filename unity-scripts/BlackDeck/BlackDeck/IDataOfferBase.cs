using System.Collections.Generic;

namespace BlackDeck;

public interface IDataOfferBase
{
	string Id { get; }

	IReadOnlyList<IDataModelItem> Items { get; }

	IOfferConfig GetConfig();
}
