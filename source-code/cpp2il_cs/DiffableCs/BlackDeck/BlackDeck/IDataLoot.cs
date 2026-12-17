namespace BlackDeck;

[NullableContext(1)]
public interface IDataLoot
{

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

}

