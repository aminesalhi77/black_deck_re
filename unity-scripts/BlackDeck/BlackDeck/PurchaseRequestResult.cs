using System.Collections.Generic;

namespace BlackDeck;

public class PurchaseRequestResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
