using System;

namespace BlackDeck;

public interface IDataModelArenaLog
{
	bool IsWin { get; }

	DateTime Time { get; }

	DataArenaLogType Type { get; }

	int CupsDelta { get; }

	IDataModelArenaPlayer Enemy { get; }

	NetworkGuildInfo GuildInfo { get; }
}
