namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodBigIconPopUp : CardBigIconPopUp
{
	[SerializeField]
	private GodCard godCard; //Field offset: 0x180

	public GodBigIconPopUp() { }

	protected virtual void ResetWindow() { }

	protected virtual void SetImage(IDeckCard deckCard) { }

}

