namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DecksBasePanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x0

		public <>c__DisplayClass83_0() { }

		[NullableContext(0)]
		internal bool <OnCardChanged>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass84_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x0

		public <>c__DisplayClass84_0() { }

		[NullableContext(0)]
		internal bool <OnCardGodsChanged>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <OnDefenceTapAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public DecksBasePanel<T> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSelectDeckAsync>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public DecksBasePanel<T> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<Int32> OnSelectedDeckChanged; //Field offset: 0x0
	private IFeatureDecks _featureDecks; //Field offset: 0x0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x0
	private IFeatureGuilds _featureGuilds; //Field offset: 0x0
	private IFeatureGods _featureGods; //Field offset: 0x0
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x0
	private IFeatureRank _featureRank; //Field offset: 0x0
	protected IFeatureAutoEquipDeck FeatureAutoEquipDeck; //Field offset: 0x0
	protected IFeatureEquipmentCollection FeatureEquipmentCollection; //Field offset: 0x0
	private IReadOnlyList<IDeckCard> _deckCards; //Field offset: 0x0
	[SerializeField]
	private bool showAutoEquipButton; //Field offset: 0x0
	private readonly List<IReadOnlyList`1<IDeckCard>> _cards; //Field offset: 0x0
	private bool _isDefencePressedOnSelectedDeck; //Field offset: 0x0
	private bool _isGray; //Field offset: 0x0
	public int _deckCount; //Field offset: 0x0
	public int _deckGodsCount; //Field offset: 0x0
	private bool _isCardEquipState; //Field offset: 0x0
	protected DeckType DeckType; //Field offset: 0x0
	protected DeckType GodsDeckType; //Field offset: 0x0
	protected string DeckId; //Field offset: 0x0
	protected IReadOnlyList<String> AvailableTags; //Field offset: 0x0
	private bool _isDefenceDeck; //Field offset: 0x0
	protected bool IsSingleDeck; //Field offset: 0x0
	[SerializeField]
	[Space]
	private AutoEquipPanel autoEquipPanel; //Field offset: 0x0
	[SerializeField]
	[Space]
	private ButtonsBar buttonsBar; //Field offset: 0x0
	[SerializeField]
	protected T deckDynamicGrid; //Field offset: 0x0
	[SerializeField]
	private DeckPanel singleDeck; //Field offset: 0x0
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x0
	[SerializeField]
	private HorizontalScrollSnap scrollSnap; //Field offset: 0x0
	[SerializeField]
	private GameObject scrollDecksState; //Field offset: 0x0
	[SerializeField]
	private GameObject singleDeckState; //Field offset: 0x0
	[SerializeField]
	private GameObject deckDescriptionState; //Field offset: 0x0
	[SerializeField]
	private TMP_Text deckDescriptionText; //Field offset: 0x0
	[SerializeField]
	[Space]
	private GameObject defenceDeckIconState; //Field offset: 0x0
	[SerializeField]
	[Space]
	private GameObject paginationState; //Field offset: 0x0
	[SerializeField]
	private ParticlePlay defenceIconEffect; //Field offset: 0x0
	[SerializeField]
	private GameObject defenceDeckButtonIconState; //Field offset: 0x0
	[SerializeField]
	private GameObject defenceDeckButtonNormalState; //Field offset: 0x0
	[SerializeField]
	private GameObject defenceDeckButtonDisabledState; //Field offset: 0x0
	[SerializeField]
	[Space]
	private GameObject deckPowerIconState; //Field offset: 0x0
	[SerializeField]
	private GameObject deckPowerIconFoilState; //Field offset: 0x0
	[SerializeField]
	private TMP_Text deckPowerText; //Field offset: 0x0
	[SerializeField]
	private TMP_Text deckNameText; //Field offset: 0x0
	[SerializeField]
	private GameObject textBarState; //Field offset: 0x0
	[SerializeField]
	private GameObject buttonsBarState; //Field offset: 0x0
	[SerializeField]
	private GameObject defenceDeckButtonState; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsEnemy>k__BackingField; //Field offset: 0x0

	public event Action<Int32> OnSelectedDeckChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public int CurrentDeckIndex
	{
		 get { } //Length: 44
	}

	public DeckPanel CurrentDeckPanel
	{
		 get { } //Length: 48
	}

	public string CurrentDeckSId
	{
		 get { } //Length: 180
	}

	protected private bool IsEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public DeckType SelectedDeckType
	{
		 get { } //Length: 8
	}

	public DecksBasePanel`1() { }

	[CompilerGenerated]
	public void add_OnSelectedDeckChanged(Action<Int32> value) { }

	public bool CheckSwapCards(ICardBase card1, CardUI card2) { }

	public int get_CurrentDeckIndex() { }

	public DeckPanel get_CurrentDeckPanel() { }

	public string get_CurrentDeckSId() { }

	[CompilerGenerated]
	protected bool get_IsEnemy() { }

	public DeckType get_SelectedDeckType() { }

	private string GetDeckId(int index) { }

	private DeckPanel GetDeckPanel(int index) { }

	public void OnAutoEquipTap() { }

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck) { }

	private void OnCardGodsChanged(IDeckCard deckCard) { }

	public void OnChangePageTap(int page) { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	public void OnDefenceDisabledTap() { }

	public void OnDefenceTap() { }

	[AsyncStateMachine(typeof(<OnDefenceTapAsync>d__77))]
	private UniTaskVoid OnDefenceTapAsync(CancellationToken token) { }

	public void OnSelectDeck() { }

	[AsyncStateMachine(typeof(<OnSelectDeckAsync>d__71))]
	private UniTaskVoid OnSelectDeckAsync(CancellationToken token) { }

	public override void Refresh() { }

	[CompilerGenerated]
	public void remove_OnSelectedDeckChanged(Action<Int32> value) { }

	public virtual void ResetElement() { }

	public void Restart() { }

	[CompilerGenerated]
	private void set_IsEnemy(bool value) { }

	public void Setup(DeckType deckType, string selectedDeck = "") { }

	public void Setup(string deckId = null, bool isDefenceDeck = false, string selectedDeck = "", DeckType deckType = 0, IReadOnlyList<String> availableTags = null) { }

	private void SetupDeckPanels(List<DeckDynamicController> decks) { }

	public void SetupEnemy(IReadOnlyList<IDeckCard> deckCards, DeckType deckType, bool isGray) { }

	public void SetupGuildWarEnemy(IReadOnlyList<IDeckCard> cards0, IReadOnlyList<IDeckCard> cards1, IReadOnlyList<IDeckCard> cards2, IReadOnlyList<IDeckCard> cardsGods0, IReadOnlyList<IDeckCard> cardsGods1, IReadOnlyList<IDeckCard> cardsGods2, bool attackDeck, int deckIndex, bool forceSelectButtonsState) { }

	public void SetUsedEquipState(bool isUseState, bool isLeader = false) { }

	public void UnEquip(IDeckCard cardData) { }

	private void UpdateAutoEquipState(bool isActive) { }

	protected void UpdateInfo(bool isDefenceAnimation = false) { }

	private void UpdatePages(int count, bool isMulti = false) { }

}

