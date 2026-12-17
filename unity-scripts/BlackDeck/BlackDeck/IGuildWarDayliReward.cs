using System.Collections.Generic;

namespace BlackDeck;

public interface IGuildWarDayliReward
{
	string WarId { get; }

	IReadOnlyList<IDataModelItem> MvpDefenseLoot { get; }

	IReadOnlyList<IDataModelItem> MvpAttackLoot { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }
}
