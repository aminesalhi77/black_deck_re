namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DeckBuilderWindowData : WindowData
{
	public string DeckId; //Field offset: 0x10
	public DeckType DeckType; //Field offset: 0x18
	public bool IsDefenceDeck; //Field offset: 0x1C
	public string SelectedDeck; //Field offset: 0x20
	public bool IsSelectMode; //Field offset: 0x28
	public IReadOnlyList<String> AvailableTags; //Field offset: 0x30

	public DeckBuilderWindowData(bool isDefenceDeck = false, string selectedDeck = "") { }

}

