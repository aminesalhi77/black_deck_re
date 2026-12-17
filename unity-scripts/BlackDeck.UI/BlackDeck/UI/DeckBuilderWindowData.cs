using System.Collections.Generic;

namespace BlackDeck.UI;

public class DeckBuilderWindowData : WindowData
{
	public string DeckId;

	public ConfigEnums.DeckType DeckType;

	public bool IsDefenceDeck;

	public string SelectedDeck;

	public bool IsSelectMode;

	public IReadOnlyList<string> AvailableTags;

	public DeckBuilderWindowData(bool isDefenceDeck = false, string selectedDeck = "")
	{
	}
}
