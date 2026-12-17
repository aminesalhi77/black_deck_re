namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConfirmNamePopupData : WindowData
{
	public string Name; //Field offset: 0x10
	public Action<String> OnResult; //Field offset: 0x18

	public ConfirmNamePopupData() { }

}

