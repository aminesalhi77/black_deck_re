namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildWarReward
{

	public GuildWarLeague League
	{
		 get { } //Length: 0
	}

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

	public GuildWarReward Reward
	{
		 get { } //Length: 0
	}

	public GuildWarLeague get_League() { }

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_MaxPosition() { }

	public int get_MinPosition() { }

	public GuildWarReward get_Reward() { }

}

