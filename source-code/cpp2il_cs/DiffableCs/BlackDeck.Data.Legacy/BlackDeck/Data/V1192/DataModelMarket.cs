namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelMarket
{
	[JsonProperty("RefreshTime")]
	public long RefreshTime; //Field offset: 0x10
	[JsonProperty("Slots")]
	public List<DataModelMarketSlot> Slots; //Field offset: 0x18
	[JsonProperty("BuyCap")]
	public Dictionary<String, Int32> BuyCap; //Field offset: 0x20
	[JsonProperty("Refreshed")]
	public bool Refreshed; //Field offset: 0x28

	public DataModelMarket() { }

}

