using System.Collections.Generic;

namespace BlackDeck;

public struct LeagueReward
{
	public IReadOnlyList<IDataModelItem> reward;

	public IReadOnlyList<IDataModelItem> rewardTop100;
}
