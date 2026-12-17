namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersPurchaseValidate : NetworkParametersBase
{
	[JsonProperty("TestPurchase")]
	public bool isTestPurchase; //Field offset: 0x88
	[JsonProperty("Receipt")]
	public string receipt; //Field offset: 0x90
	[JsonProperty("IsSubscription")]
	public bool isSubscription; //Field offset: 0x98
	[JsonProperty("ShopPackId")]
	public string shopPackId; //Field offset: 0xA0
	[JsonProperty("ProductId")]
	public string productId; //Field offset: 0xA8
	[JsonProperty("OfferId")]
	public string offerId; //Field offset: 0xB0
	[JsonProperty("Price")]
	public float price; //Field offset: 0xB8
	[JsonProperty("TransactionId")]
	public string transactionId; //Field offset: 0xC0
	[JsonProperty("Loot")]
	public IReadOnlyList<IDataModelItem> loot; //Field offset: 0xC8
	[JsonProperty("IsSayKitBillingService")]
	public bool isSayKitBillingService; //Field offset: 0xD0

	public NetworkParametersPurchaseValidate() { }

}

