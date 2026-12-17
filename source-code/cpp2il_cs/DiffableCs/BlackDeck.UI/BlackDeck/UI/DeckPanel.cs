namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DeckPanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CardUI, Boolean> <>9__29_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<CardUI, String> <>9__29_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<CardUI, String> <>9__29_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__32_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__32_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_CardIds>b__29_0(CardUI c) { }

		[NullableContext(0)]
		internal string <get_CardIds>b__29_1(CardUI c) { }

		[NullableContext(0)]
		internal string <get_CardIds>b__29_2(CardUI c) { }

		[NullableContext(0)]
		internal bool <Setup>b__32_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <Setup>b__32_1(IDeckCard c) { }

	}

	[SerializeField]
	protected GameObject normalState; //Field offset: 0x50
	[SerializeField]
	protected GameObject godsState; //Field offset: 0x58
	[SerializeField]
	[Space]
	protected CardHeroUI heroCard; //Field offset: 0x60
	[SerializeField]
	protected List<CardUI> deckCards; //Field offset: 0x68
	[SerializeField]
	protected List<GodCard> godsCards; //Field offset: 0x70
	[SerializeField]
	protected List<DeckCardColor> cardColors; //Field offset: 0x78
	[SerializeField]
	protected Color grayColor; //Field offset: 0x80
	[SerializeField]
	protected RectTransform godsStateRect; //Field offset: 0x90
	[SerializeField]
	protected float godsGrayScale; //Field offset: 0x98
	private IFeatureDecks _featureDecks; //Field offset: 0xA0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xA8
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0xB0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xB8
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0xC0
	private IFeatureGods _featureGods; //Field offset: 0xC8
	private string _deckSId; //Field offset: 0xD0
	private DeckType _deckType; //Field offset: 0xD8
	private bool _isGray; //Field offset: 0xDC
	private bool _isGods; //Field offset: 0xDD
	private readonly List<CardUI> AllCards; //Field offset: 0xE0

	public List<String> CardIds
	{
		 get { } //Length: 608
	}

	public IReadOnlyList<CardUI> DeckCards
	{
		 get { } //Length: 28
	}

	public string DeckSId
	{
		 get { } //Length: 8
	}

	public CardHeroUI HeroCard
	{
		 get { } //Length: 8
	}

	public string LeaderId
	{
		 get { } //Length: 188
	}

	public DeckPanel() { }

	private void CheckAltarSlot(CardUI deckCard, int index) { }

	public bool CheckSwapCards(ICardBase card1, CardUI card2) { }

	public List<String> get_CardIds() { }

	public IReadOnlyList<CardUI> get_DeckCards() { }

	public string get_DeckSId() { }

	public CardHeroUI get_HeroCard() { }

	public string get_LeaderId() { }

	private IDeckCard GetCard(IReadOnlyList<IDeckCard> cards, ref int index) { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	public void Refresh() { }

	public virtual void ResetElement() { }

	private void SetColorGray(bool isGray) { }

	public void Setup(string deckSId, DeckType deckType) { }

	public void Setup(IReadOnlyList<IDeckCard> cards, DeckType deckType, bool isGray) { }

	public void SetUsedEquipState(bool isUseState, bool isLeader = false) { }

	public void UnEquip(IDeckCard cardData) { }

	private void UpdateNotAllowedState(CardUI cardUI) { }

	private void UpdateNotAllowedStates() { }

}

