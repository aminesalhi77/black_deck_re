using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelArenaInfo
{
	IReadOnlyList<IDataModelArenaPlayer> Enemies { get; }

	IReadOnlyList<IDataModelArenaLog> Logs { get; }
}
