using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck.Features;

internal class CardAbilityComparisonResult : ICardAbilityComparisonResult
{
	public IConfigAbilityBase FirstAbility { get; set; }

	public IConfigAbilityBase SecondAbility { get; set; }

	public List<CardDifference> Differences { get; set; }

	IConfigAbilityBase ICardAbilityComparisonResult.FirstAbility => null;

	IConfigAbilityBase ICardAbilityComparisonResult.SecondAbility => null;

	IReadOnlyList<ICardDifference> ICardAbilityComparisonResult.Differences => null;

	public bool HasDifference(CardPropertyType property)
	{
		return false;
	}

	public ICardDifference GetDifference(CardPropertyType property)
	{
		return null;
	}

	public CardAbilityComparisonResult(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility, List<CardDifference> differences)
	{
	}
}
