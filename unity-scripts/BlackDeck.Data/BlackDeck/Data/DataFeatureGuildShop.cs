using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureGuildShop : DataFeatureBase
{
	private Dictionary<string, IReadOnlyList<IDataModelItem>> _slotByLootCache;

	public IReadOnlyList<IDataModelItem> GetSlotLootById(string slotId, IGameRandom random = null)
	{
		return null;
	}

	public void UpdateSlotLoot(string slotId, IGameRandom random = null)
	{
	}
}
