namespace BlackDeck.Config;

public class DataLootEvent : DataLootStage, IDataLootEvent, IDataLootStage, IDataLoot
{
	[SerializeField]
	private int visibleLootCount; //Field offset: 0x3C

	public override int VisibleLootCount
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	internal DataLootEvent(int staminaCost, int visibleLootCount, List<DataLootConfig> loot) { }

	public override int get_VisibleLootCount() { }

}

