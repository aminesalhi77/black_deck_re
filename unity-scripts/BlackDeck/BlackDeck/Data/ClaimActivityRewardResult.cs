using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class ClaimActivityRewardResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
