namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ButtonBar : BaseElement
{
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x30
	[SerializeField]
	private GameObject normalCardsState; //Field offset: 0x38
	[SerializeField]
	private GameObject normalGodsState; //Field offset: 0x40
	[SerializeField]
	private GameObject activeCardsState; //Field offset: 0x48
	[SerializeField]
	private GameObject activeGodsState; //Field offset: 0x50

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public ButtonBar() { }

	public SwapStateButton get_Button() { }

	public void Setup(bool isGods) { }

}

