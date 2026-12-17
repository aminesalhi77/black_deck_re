using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildWarClaimWeeklyRewards : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
