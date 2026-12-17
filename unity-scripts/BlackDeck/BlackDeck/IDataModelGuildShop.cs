using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildShop
{
	IReadOnlyDictionary<string, int> Limits { get; }

	IReadOnlyDictionary<string, long> TimerSlots { get; }

	int TimerSlotsAlert { get; }

	bool IsAlert { get; }
}
