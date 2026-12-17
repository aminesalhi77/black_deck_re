namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DeckDynamicController
{
	public string SId; //Field offset: 0x10
	public IReadOnlyList<IDeckCard> Cards; //Field offset: 0x18
	public DeckType DeckType; //Field offset: 0x20

	public DeckDynamicController() { }

}

