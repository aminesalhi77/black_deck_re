using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildBuyShopItem : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
