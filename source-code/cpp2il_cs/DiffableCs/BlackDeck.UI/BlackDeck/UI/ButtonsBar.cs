namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ButtonsBar : BaseElement
{
	[SerializeField]
	private List<ButtonBar> buttons; //Field offset: 0x30
	[SerializeField]
	private GameObject decorLeft; //Field offset: 0x38
	[SerializeField]
	private GameObject decorRight; //Field offset: 0x40
	[SerializeField]
	private int maxPageDecor; //Field offset: 0x48

	public ButtonsBar() { }

	public void SetState(int index) { }

	public void Setup(bool isGods, int isGodsIndex, int count) { }

}

