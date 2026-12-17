namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FeaturedContainer : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x10
		[Nullable(0)]
		public FeaturedContainer <>4__this; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <Setup>b__0() { }

	}

	[SerializeField]
	private GameObject bigCardState; //Field offset: 0x30
	[SerializeField]
	private FeaturedBigCard featuredBigCard; //Field offset: 0x38
	[SerializeField]
	private SummonCardInfoPanel summonCardInfoPanel; //Field offset: 0x40
	[SerializeField]
	private Transform leftCardsRoot; //Field offset: 0x48
	[SerializeField]
	private Transform rightCardsRoot; //Field offset: 0x50
	[SerializeField]
	private int cardsBlockCount; //Field offset: 0x58
	private readonly Queue<CardFakeUI> _cards; //Field offset: 0x60
	private IDeckCard _mainCard; //Field offset: 0x68
	private int _mainCardIndex; //Field offset: 0x70

	public FeaturedContainer() { }

	public void OnCardBigTap() { }

	private void OnCardTap(IDeckCard deckCard) { }

	public virtual void ResetElement() { }

	public void Setup(IEnumerable<IConfigCard> cards, bool is3DChip) { }

}

