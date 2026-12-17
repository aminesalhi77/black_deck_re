using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class ClaimDailyRewardResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
