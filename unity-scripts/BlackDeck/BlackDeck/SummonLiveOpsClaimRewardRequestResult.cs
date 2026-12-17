using System.Collections.Generic;

namespace BlackDeck;

public sealed class SummonLiveOpsClaimRewardRequestResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
