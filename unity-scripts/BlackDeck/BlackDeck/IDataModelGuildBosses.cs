using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildBosses
{
	IReadOnlyDictionary<ConfigEnums.GuildBossType, IDataModelGuildBoss> Bosses { get; }

	IReadOnlyList<string> UsedCards { get; }

	bool IsUnlockedShow { get; }

	bool IsAlert { get; }
}
