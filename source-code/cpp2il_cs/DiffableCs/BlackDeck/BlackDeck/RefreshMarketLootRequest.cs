namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class RefreshMarketLootRequest : BaseRequest<RefreshMarketLootRequest, RefreshMarketLootRequestResult>
{
	public bool IsPurchase; //Field offset: 0x48
	public DateTime Time; //Field offset: 0x50

	public RefreshMarketLootRequest() { }

}

