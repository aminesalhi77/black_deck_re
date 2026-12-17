using System.Collections.Generic;

namespace BlackDeck;

public sealed class TowerFinishBattleResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
