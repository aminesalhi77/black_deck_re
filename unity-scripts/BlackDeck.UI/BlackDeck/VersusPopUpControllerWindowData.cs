using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class VersusPopUpControllerWindowData : WindowData
{
	public IReadOnlyList<IBattleCard> AllyCards { get; }

	public IReadOnlyList<IBattleCard> EnemyCards { get; }

	public VersusPopUpControllerWindowData(IReadOnlyList<IBattleCard> allyCards, IReadOnlyList<IBattleCard> enemyCards)
	{
	}
}
