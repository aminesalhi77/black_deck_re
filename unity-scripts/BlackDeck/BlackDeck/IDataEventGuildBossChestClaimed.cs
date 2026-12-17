using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventGuildBossChestClaimed : IDataEventBase, IEventBase
{
	ConfigEnums.GuildBossDifficulty BossDifficulty { get; }

	string BossName { get; }

	IReadOnlyList<IDataModelItem> Rewards { get; }

	string ChestId { get; }

	bool IsExtraChest { get; }
}
