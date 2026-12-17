using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelTowerLoot
{
	IReadOnlyList<IDataModelItem> GetGoldReward { get; }

	IReadOnlyList<IDataModelItem> GetChestReward { get; }

	IReadOnlyList<IDataModelItem> GetChestFinalReward { get; }

	IReadOnlyList<IDataModelItem> GetCheckPointReward { get; }
}
