using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class PurchaseShopRewardRequestResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Reward;
}
