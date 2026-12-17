using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildLevelData
{
	int GuildLevel { get; }

	int Exp { get; }

	IReadOnlyList<IDataLootConfig> Rewards { get; }
}
