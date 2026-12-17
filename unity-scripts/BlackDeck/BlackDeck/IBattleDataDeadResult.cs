using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleDataDeadResult
{
	string CardConfigId { get; }

	IReadOnlyList<string> LastAttackingCardTags { get; }

	int TurnWhenDied { get; }
}
