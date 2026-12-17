namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarManageDecksCardsPanel : BaseElement
{
	[SerializeField]
	private GameObject godCardsState; //Field offset: 0x30
	[SerializeField]
	private GameObject cardsState; //Field offset: 0x38
	[SerializeField]
	private List<GodCard> godCards; //Field offset: 0x40
	[SerializeField]
	private List<SimpleCard> cards; //Field offset: 0x48

	public GuildWarManageDecksCardsPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards, bool isGods) { }

	private void SetupCards(IReadOnlyList<IDeckCard> targetDeckCards) { }

	private void SetupGodCards(IReadOnlyList<IDeckCard> targetDeckCards) { }

}

