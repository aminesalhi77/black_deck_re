using System.Collections.Generic;

namespace BlackDeck;

public interface IDataLoot
{
	IReadOnlyList<IDataLootConfig> Loot { get; }
}
