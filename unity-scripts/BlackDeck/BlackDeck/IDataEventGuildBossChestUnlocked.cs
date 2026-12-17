namespace BlackDeck;

public interface IDataEventGuildBossChestUnlocked : IDataEventBase, IEventBase
{
	IConfigGuildBossDifficulty BossDifficultyConfig { get; }

	string ChestId { get; }

	long Damage { get; }
}
