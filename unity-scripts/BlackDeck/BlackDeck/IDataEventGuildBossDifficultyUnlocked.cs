namespace BlackDeck;

public interface IDataEventGuildBossDifficultyUnlocked : IDataEventBase, IEventBase
{
	ConfigEnums.GuildBossType BossType { get; }

	ConfigEnums.GuildBossDifficulty BossDifficulty { get; }
}
