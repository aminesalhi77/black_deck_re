namespace BlackDeck.Data;

public sealed class DataEventGuildBossChestUnlocked : IDataEventGuildBossChestUnlocked, IDataEventBase, IEventBase
{
	public IConfigGuildBossDifficulty BossDifficultyConfig { get; }

	public string ChestId { get; }

	public long Damage { get; }

	public DataEventGuildBossChestUnlocked(IConfigGuildBossDifficulty bossDifficultyConfig, string chestId, long damage)
	{
	}
}
