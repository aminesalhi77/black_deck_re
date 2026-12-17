namespace BlackDeck;

public interface IDataEventGuildBossDifficultyUnlocked : IDataEventBase, IEventBase
{

	public GuildBossDifficulty BossDifficulty
	{
		 get { } //Length: 0
	}

	public GuildBossType BossType
	{
		 get { } //Length: 0
	}

	public GuildBossDifficulty get_BossDifficulty() { }

	public GuildBossType get_BossType() { }

}

