namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarGodVictoryDefeatCardsPanel : BaseElement
{
	[SerializeField]
	private List<GodCard> cards; //Field offset: 0x30

	public GuildWarGodVictoryDefeatCardsPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards) { }

}

