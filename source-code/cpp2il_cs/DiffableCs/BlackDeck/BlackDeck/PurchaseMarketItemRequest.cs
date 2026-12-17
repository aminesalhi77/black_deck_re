namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class PurchaseMarketItemRequest : BaseRequest<PurchaseMarketItemRequest, PurchaseMarketItemRequestResult>
{
	public int Id; //Field offset: 0x48

	[JsonConstructor]
	public PurchaseMarketItemRequest() { }

	public PurchaseMarketItemRequest(int id) { }

}

