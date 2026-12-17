using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildWarReward
{
	ConfigEnums.GuildWarReward Reward { get; }

	ConfigEnums.GuildWarLeague League { get; }

	int MinPosition { get; }

	int MaxPosition { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }
}
