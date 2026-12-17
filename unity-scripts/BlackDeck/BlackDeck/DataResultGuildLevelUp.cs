using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildLevelUp : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;

	public int NewShopSlotsCount;
}
