using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class LootPopUpControllerWindowData : WindowData
{
	private IReadOnlyList<IDataModelItem> _items;

	private int _level;

	public IReadOnlyList<IDataModelItem> Items => null;

	public int Level => 0;

	public LootPopUpControllerWindowData(IReadOnlyList<IDataModelItem> items)
	{
	}

	public LootPopUpControllerWindowData(int level)
	{
	}
}
