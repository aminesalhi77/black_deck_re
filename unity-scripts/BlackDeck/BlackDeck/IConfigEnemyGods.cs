using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigEnemyGods
{
	IReadOnlyList<IStageCardsConfig> EnemyCards { get; }
}
