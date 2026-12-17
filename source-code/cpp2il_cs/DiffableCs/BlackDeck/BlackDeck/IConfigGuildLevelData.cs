namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildLevelData
{

	public int Exp
	{
		 get { } //Length: 0
	}

	public int GuildLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Rewards
	{
		 get { } //Length: 0
	}

	public int get_Exp() { }

	public int get_GuildLevel() { }

	public IReadOnlyList<IDataLootConfig> get_Rewards() { }

}

