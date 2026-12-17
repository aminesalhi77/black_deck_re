namespace BlackDeck;

[NullableContext(1)]
public interface IDataLoots
{

	public IReadOnlyList<IDataLoot> Loot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLoot> get_Loot() { }

}

