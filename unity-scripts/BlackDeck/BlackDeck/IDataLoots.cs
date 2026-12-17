using System.Collections.Generic;

namespace BlackDeck;

public interface IDataLoots
{
	IReadOnlyList<IDataLoot> Loot { get; }
}
