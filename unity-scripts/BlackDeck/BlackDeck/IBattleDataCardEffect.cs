using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleDataCardEffect
{
	string TargetCardId { get; }

	bool IsTargetCardEnemy { get; }

	string SourceCardId { get; }

	List<string> Tags { get; }
}
