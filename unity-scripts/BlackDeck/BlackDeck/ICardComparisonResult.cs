using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface ICardComparisonResult
{
	IDeckCard FirstCard { get; }

	IDeckCard SecondCard { get; }

	IReadOnlyList<ICardDifference> Differences { get; }

	bool HasDifference(CardPropertyType property);

	ICardDifference GetDifference(CardPropertyType property);
}
