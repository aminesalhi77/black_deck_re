using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck.Features;

internal class CardComparisonResult : ICardComparisonResult
{
	public IDeckCard FirstCard { get; set; }

	public IDeckCard SecondCard { get; set; }

	public List<CardDifference> Differences { get; set; }

	IDeckCard ICardComparisonResult.FirstCard => null;

	IDeckCard ICardComparisonResult.SecondCard => null;

	IReadOnlyList<ICardDifference> ICardComparisonResult.Differences => null;

	public bool HasDifference(CardPropertyType property)
	{
		return false;
	}

	public ICardDifference GetDifference(CardPropertyType property)
	{
		return null;
	}

	public CardComparisonResult(IDeckCard firstCard, IDeckCard secondCard, List<CardDifference> differences)
	{
	}
}
