namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DropInfoTextPopUp : InfoPopUp
{
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x1B8
	[SerializeField]
	private TMP_Text tipText; //Field offset: 0x1C0

	public DropInfoTextPopUp() { }

	public void Setup(string title, string text, RectTransform rect) { }

}

