namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelMarketLootItem
{
	[JsonProperty("Item")]
	public DataModelItem Item; //Field offset: 0x10
	[JsonProperty("Id")]
	public string Id; //Field offset: 0x18
	[JsonProperty("Price")]
	public int Price; //Field offset: 0x20
	[JsonProperty("IsPurchase")]
	public bool IsPurchase; //Field offset: 0x24

	[JsonConstructor]
	public DataModelMarketLootItem() { }

	public DataModelMarketLootItem(string id, int price) { }

}

