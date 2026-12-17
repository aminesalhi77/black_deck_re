namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarVictoryDefeatCardsPanel : BaseElement
{
	[SerializeField]
	private Transform[] cardsRoot; //Field offset: 0x30
	private readonly List<GuildWarVictoryDefeatCard> _items; //Field offset: 0x38

	public GuildWarVictoryDefeatCardsPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards, Dictionary<String, ICardLevelProgress> progressValues) { }

}

