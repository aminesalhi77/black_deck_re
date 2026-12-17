using System.Collections.Generic;

namespace BlackDeck;

public class PurchaseResult
{
	public bool IsSuccess;

	public IReadOnlyList<IDataModelItem> Rewards;
}
