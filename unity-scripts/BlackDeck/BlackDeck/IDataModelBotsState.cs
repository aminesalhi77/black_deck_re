using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelBotsState
{
	long CalculatedTime { get; }

	int LastScreenOpenedPoints { get; }

	IReadOnlyList<ILiveOpsEntity> Bots { get; }
}
