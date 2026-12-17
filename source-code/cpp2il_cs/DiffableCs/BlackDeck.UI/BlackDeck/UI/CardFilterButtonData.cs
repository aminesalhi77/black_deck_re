namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardFilterButtonData
{
	[SerializeField]
	private CardTypes cardType; //Field offset: 0x10
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x18

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public CardTypes CardType
	{
		 get { } //Length: 8
	}

	public CardFilterButtonData() { }

	public SwapStateButton get_Button() { }

	public CardTypes get_CardType() { }

}

