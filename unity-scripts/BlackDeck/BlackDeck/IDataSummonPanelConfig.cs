using System.Collections.Generic;

namespace BlackDeck;

public interface IDataSummonPanelConfig
{
	string Name { get; }

	IReadOnlyList<IDataSummonItem> Items { get; }

	int Price { get; }

	int Price10 { get; }
}
