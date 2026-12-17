using System;

namespace BlackDeck;

public interface IDataModelSparringPitSlot
{
	int Level { get; }

	string CardId { get; }

	DateTime Timer { get; }

	int TimeToLevelUp { get; }
}
