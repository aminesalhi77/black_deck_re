namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataLoots : IDataLoots
{
	[SerializeField]
	private List<DataLoot> loot; //Field offset: 0x10

	public override IReadOnlyList<IDataLoot> Loot
	{
		 get { } //Length: 8
	}

	internal DataLoots(List<DataLoot> loot) { }

	public override IReadOnlyList<IDataLoot> get_Loot() { }

}

