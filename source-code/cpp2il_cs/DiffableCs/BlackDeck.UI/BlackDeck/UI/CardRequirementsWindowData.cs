namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardRequirementsWindowData : WindowData
{
	public IDeckCard Selected; //Field offset: 0x10
	public IDeckCard Requirements; //Field offset: 0x18

	public CardRequirementsWindowData() { }

}

