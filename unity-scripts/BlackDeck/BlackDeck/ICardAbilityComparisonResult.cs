using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface ICardAbilityComparisonResult
{
	IConfigAbilityBase FirstAbility { get; }

	IConfigAbilityBase SecondAbility { get; }

	IReadOnlyList<ICardDifference> Differences { get; }

	bool HasDifference(CardPropertyType property);

	ICardDifference GetDifference(CardPropertyType property);
}
