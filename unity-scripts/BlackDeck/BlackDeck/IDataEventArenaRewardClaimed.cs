using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventArenaRewardClaimed : IDataEventBase, IEventBase
{
	DataTypes.Leagues League { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }

	bool IsAutoClaim { get; }

	int CrystalLeagueRewardPosition { get; }
}
