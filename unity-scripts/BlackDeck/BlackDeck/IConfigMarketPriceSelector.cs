using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMarketPriceSelector
{
	string Id { get; }

	IReadOnlyList<IConfigMarketPriceWeight> PriceInfo { get; }
}
