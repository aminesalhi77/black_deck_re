using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildBossDifficulty
{
	long Damage { get; }

	IReadOnlyList<IDataModelGuildBossChest> Chests { get; }
}
