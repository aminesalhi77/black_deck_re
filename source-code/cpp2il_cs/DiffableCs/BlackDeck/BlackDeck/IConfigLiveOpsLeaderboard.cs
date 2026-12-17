namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsLeaderboard
{

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public int MaxPosition
	{
		 get { } //Length: 0
	}

	public int MinPosition
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_MaxPosition() { }

	public int get_MinPosition() { }

}

