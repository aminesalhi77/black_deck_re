using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventArenaRewardClaimed : IDataEventArenaRewardClaimed, IDataEventBase, IEventBase
{
	public DataTypes.Leagues League { get; }

	public IReadOnlyList<IDataModelItem> Loot { get; }

	public int CrystalLeagueRewardPosition { get; }

	public bool IsAutoClaim { get; }

	public DataEventArenaRewardClaimed(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, int crystalLeagueRewardPosition, bool isAutoClaim)
	{
	}
}
