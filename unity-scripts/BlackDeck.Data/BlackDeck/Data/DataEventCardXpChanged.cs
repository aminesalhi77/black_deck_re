using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventCardXpChanged : IDataEventCardXpChanged, IDataEventBase, IEventBase
{
	public DataEventCardXpPlace DataEventPlace { get; }

	public string CardId { get; }

	public int GainedCardExp { get; }

	public string Source { get; }

	public bool IsBattleWin { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, (int count, int exp)> ResourceSpendDict { get; }

	public IReadOnlyDictionary<IDeckCard, int> CardSpendDict { get; }

	public int SparringPitSlotIndex { get; }

	public int SparringPitSlotLevel { get; }

	public bool IsSparringPitLevelUp { get; }

	public int SparringPitTimeLevelUp { get; }

	public int TimeFromPrevious { get; }

	public DataEventCardXpChanged(string cardId, int gainedCardExp, DataEventCardXpPlace place)
	{
	}

	public DataEventCardXpChanged(string cardId, string source, int gainedCardExp, bool isBattleWin)
	{
	}

	public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<ConfigEnums.ResourceType, (int count, int exp)> resourceSpendDict)
	{
	}

	public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<IDeckCard, int> cardSpendDict)
	{
	}

	public DataEventCardXpChanged(string cardId, int gainedCardExp, int sparringPitSlotIndex, int sparringPitSlotLevel, int timeToLevelUp, bool isLevelUp, int timeFromPrevious)
	{
	}
}
