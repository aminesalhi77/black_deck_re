using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardXpChanged : IDataEventBase, IEventBase
{
	DataEventCardXpPlace DataEventPlace { get; }

	string CardId { get; }

	int GainedCardExp { get; }

	string Source { get; }

	bool IsBattleWin { get; }

	IReadOnlyDictionary<ConfigEnums.ResourceType, (int count, int exp)> ResourceSpendDict { get; }

	IReadOnlyDictionary<IDeckCard, int> CardSpendDict { get; }

	int SparringPitSlotIndex { get; }

	int SparringPitSlotLevel { get; }

	bool IsSparringPitLevelUp { get; }

	int SparringPitTimeLevelUp { get; }

	int TimeFromPrevious { get; }
}
