namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelIndexSummon
{
	[JsonProperty("SummonType")]
	public string summonType; //Field offset: 0x10
	[JsonProperty("Indexes")]
	public List<Int32> indexes; //Field offset: 0x18

	[JsonConstructor]
	public DataModelIndexSummon() { }

	public DataModelIndexSummon(string newSummonType, Int32[] newIndexes) { }

}

