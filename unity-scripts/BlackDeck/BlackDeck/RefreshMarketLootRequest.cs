using System;

namespace BlackDeck;

public class RefreshMarketLootRequest : BaseRequest<RefreshMarketLootRequest, RefreshMarketLootRequestResult>
{
	public bool IsPurchase;

	public DateTime Time;
}
