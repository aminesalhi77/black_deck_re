using System.Collections.Generic;

namespace BlackDeck;

public interface IDataLootStages
{
	IReadOnlyList<IDataLootStage> Loots { get; }
}
