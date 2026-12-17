namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelMarketSlot
{
	[JsonProperty("IsLock")]
	public bool IsLock; //Field offset: 0x10
	[JsonProperty("LootItem")]
	public DataModelMarketLootItem LootItem; //Field offset: 0x18

	[JsonConstructor]
	private DataModelMarketSlot() { }

	public DataModelMarketSlot(bool isLock, DataModelMarketLootItem item) { }

}

