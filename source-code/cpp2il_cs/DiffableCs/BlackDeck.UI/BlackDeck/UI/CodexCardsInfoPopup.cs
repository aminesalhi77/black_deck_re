namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexCardsInfoPopup : CardInfoPopUp
{
	[Header("Components")]
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x278
	[SerializeField]
	private TMP_Text titleNewCardsCountText; //Field offset: 0x280

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CodexCardsInfoPopup() { }

	public virtual WindowType get_WindowType() { }

	public void Setup(IDeckCard deckCard, List<IDeckCard> cards) { }

}

