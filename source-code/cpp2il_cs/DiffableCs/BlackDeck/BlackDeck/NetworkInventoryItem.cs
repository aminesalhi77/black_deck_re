namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkInventoryItem
{
	[JsonProperty("TransactionId")]
	public string transactionId; //Field offset: 0x10
	[JsonProperty("ShopPackId")]
	public string shopPackId; //Field offset: 0x18
	[JsonProperty("ProductId")]
	public string productId; //Field offset: 0x20
	[JsonProperty("OfferId")]
	public string offerId; //Field offset: 0x28
	[JsonProperty("Time")]
	public long time; //Field offset: 0x30
	[JsonProperty("Price")]
	public float price; //Field offset: 0x38
	[JsonProperty("IsConsumed")]
	public bool isConsumed; //Field offset: 0x3C
	[JsonProperty("Loot")]
	public IReadOnlyList<IDataModelItem> loot; //Field offset: 0x40

	public NetworkInventoryItem() { }

}

