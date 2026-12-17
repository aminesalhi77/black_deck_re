using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildBoss
{
	int Revision { get; }

	bool IsActive { get; }

	IReadOnlyDictionary<ConfigEnums.GuildBossDifficulty, IDataModelGuildBossDifficulty> Difficulties { get; }

	ConfigEnums.GuildBossDifficulty OpenDifficulty { get; }
}
