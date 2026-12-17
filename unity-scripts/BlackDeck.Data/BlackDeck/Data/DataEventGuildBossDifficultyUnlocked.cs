namespace BlackDeck.Data;

public sealed class DataEventGuildBossDifficultyUnlocked : IDataEventGuildBossDifficultyUnlocked, IDataEventBase, IEventBase
{
	public ConfigEnums.GuildBossType BossType { get; }

	public ConfigEnums.GuildBossDifficulty BossDifficulty { get; }

	public DataEventGuildBossDifficultyUnlocked(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty)
	{
	}
}
