namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataLoot : IDataLoot
{
	[SerializeField]
	protected List<DataLootConfig> loot; //Field offset: 0x10

	[JsonProperty("loot")]
	public override IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 8
	}

	internal DataLoot(List<DataLootConfig> loot) { }

	public override IReadOnlyList<IDataLootConfig> get_Loot() { }

}

