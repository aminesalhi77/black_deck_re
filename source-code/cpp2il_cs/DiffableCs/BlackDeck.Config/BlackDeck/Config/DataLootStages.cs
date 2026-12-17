namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataLootStages : IDataLootStages
{
	[SerializeField]
	private List<DataLootStage> loots; //Field offset: 0x10

	public override IReadOnlyList<IDataLootStage> Loots
	{
		 get { } //Length: 8
	}

	public DataLootStages(List<DataLootStage> loots) { }

	public override IReadOnlyList<IDataLootStage> get_Loots() { }

}

