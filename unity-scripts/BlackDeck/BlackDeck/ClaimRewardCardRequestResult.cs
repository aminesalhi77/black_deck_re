using System.Collections.Generic;

namespace BlackDeck;

public class ClaimRewardCardRequestResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Reward;
}
