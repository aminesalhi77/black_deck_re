using Newtonsoft.Json;

namespace BlackDeck;

public class PurchaseMarketItemRequest : BaseRequest<PurchaseMarketItemRequest, PurchaseMarketItemRequestResult>
{
	public int Id;

	[JsonConstructor]
	public PurchaseMarketItemRequest()
	{
	}

	public PurchaseMarketItemRequest(int id)
	{
	}
}
