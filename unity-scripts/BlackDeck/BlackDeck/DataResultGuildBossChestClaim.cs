using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildBossChestClaim : BaseResult
{
	public IDataModelGuildBossChest ChestData;

	public IReadOnlyList<IDataModelItem> Rewards;
}
