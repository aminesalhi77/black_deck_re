namespace BlackDeck;

[NullableContext(1)]
public interface ILoreViewRewardConfig
{

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_Rank() { }

}

