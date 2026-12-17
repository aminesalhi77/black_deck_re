namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardAlertWindowData : WindowData
{
	public string CardId; //Field offset: 0x10
	public Action OnComlete; //Field offset: 0x18

	public CardAlertWindowData() { }

}

