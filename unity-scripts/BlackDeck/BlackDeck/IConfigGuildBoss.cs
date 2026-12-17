using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildBoss
{
	ConfigEnums.GuildBossType BossType { get; }

	string BigIcon { get; }

	string Banner { get; }

	string Back { get; }

	IReadOnlyList<IConfigGuildBossDifficulty> Difficulties { get; }

	DateTime StartTime { get; }

	int ActiveMinutes { get; }

	int DisableMinutes { get; }

	string NameLocKey { get; }

	string DescriptionLocKey { get; }

	IConfigGuildBossDifficulty? GetGuildBossDifficulty(ConfigEnums.GuildBossDifficulty guildBossDifficulty);
}
