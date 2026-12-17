namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelActivityReward
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards; //Field offset: 0x10
	[JsonProperty("c")]
	public bool IsClaim; //Field offset: 0x18

	[JsonConstructor]
	public DataModelActivityReward() { }

	public DataModelActivityReward(IReadOnlyList<DataModelItem> rewards, bool isClaim) { }

}

