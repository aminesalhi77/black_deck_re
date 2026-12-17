using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuilds
{
	string GuildId { get; }

	GuildRole GuildRole { get; }

	bool IsLegendarySundayActive { get; }

	bool IsShowJoinedPopUp { get; }

	bool IsShowKickedPopUp { get; }

	bool IsQuestsNewAlert { get; }

	int GuildLevel { get; }

	int JoinGuildLevel { get; }

	IReadOnlyDictionary<int, bool> LevelRewards { get; }
}
