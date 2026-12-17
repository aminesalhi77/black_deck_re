using Newtonsoft.Json;

namespace BlackDeck;

public class OfferPurchaseRequest : PurchaseRequestBase
{
	public NetworkInventoryItem? NetworkInventoryItem { get; }

	[JsonConstructor]
	public OfferPurchaseRequest()
	{
	}

	public OfferPurchaseRequest(string itemId, NetworkInventoryItem? item = null)
	{
	}
}
