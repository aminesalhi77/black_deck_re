using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventGuildBossChestClaimed : IDataEventGuildBossChestClaimed, IDataEventBase, IEventBase
{
	public ConfigEnums.GuildBossDifficulty BossDifficulty { get; }

	public string BossName { get; }

	public IReadOnlyList<IDataModelItem> Rewards { get; }

	public string ChestId { get; }

	public bool IsExtraChest { get; }

	public DataEventGuildBossChestClaimed(ConfigEnums.GuildBossDifficulty bossDifficulty, string bossName, IReadOnlyList<IDataModelItem> rewards, string chestId, bool isExtraChest)
	{
	}
}
