namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelFragmentSummon
{
	[JsonProperty("Shards")]
	public Dictionary<String, Int32> shards; //Field offset: 0x10
	[JsonProperty("Limit")]
	public Dictionary<String, Int32> limit; //Field offset: 0x18

	public DataModelFragmentSummon() { }

}

