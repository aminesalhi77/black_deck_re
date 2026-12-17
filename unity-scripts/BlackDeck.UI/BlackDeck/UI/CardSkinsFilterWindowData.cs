using System;

namespace BlackDeck.UI;

public class CardSkinsFilterWindowData : WindowData
{
	public int Type { get; private set; }

	public int Faction { get; private set; }

	public int Tribe { get; private set; }

	public int Rarity { get; private set; }

	public Action<int, int, int, int> Callback { get; }

	public CardSkinsFilterWindowData(Action<int, int, int, int> callback, int type = 0, int faction = 0, int tribe = 0, int rarity = 0)
	{
	}

	public void SetParams(int type, int faction, int tribe, int rarity)
	{
	}
}
