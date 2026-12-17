namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventGuildBossChestUnlocked : IDataEventBase, IEventBase
{

	public IConfigGuildBossDifficulty BossDifficultyConfig
	{
		 get { } //Length: 0
	}

	public string ChestId
	{
		 get { } //Length: 0
	}

	public long Damage
	{
		 get { } //Length: 0
	}

	public IConfigGuildBossDifficulty get_BossDifficultyConfig() { }

	public string get_ChestId() { }

	public long get_Damage() { }

}

