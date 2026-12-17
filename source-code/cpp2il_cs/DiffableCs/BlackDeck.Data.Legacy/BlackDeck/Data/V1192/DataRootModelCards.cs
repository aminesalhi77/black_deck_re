namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelCards
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards; //Field offset: 0x10
	[JsonProperty("FoundCards")]
	public List<String> FoundCards; //Field offset: 0x18
	[JsonProperty("NewFoundCards")]
	public List<String> NewFoundCards; //Field offset: 0x20
	[JsonProperty("ClaimRewardCards")]
	public List<String> ClaimRewardCards; //Field offset: 0x28
	[JsonProperty("SummonIndices")]
	public List<DataModelIndexSummon> SummonIndices; //Field offset: 0x30

	public DataRootModelCards() { }

	public DataRootModelCards(List<DataModelCard> cards) { }

	public DataRootModelCards(List<DataModelCard> cards, List<DataModelIndexSummon> indexes) { }

}

