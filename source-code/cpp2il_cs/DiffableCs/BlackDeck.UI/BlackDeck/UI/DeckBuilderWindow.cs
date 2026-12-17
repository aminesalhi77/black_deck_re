namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DeckBuilderWindow : BaseWindowWithData<DeckBuilderWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__64_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDeckCard, Boolean> <>9__78_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__78_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__78_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__78_6; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__78_11; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnCardTap>b__64_0(IBaseWindow w) { }

		internal bool <SetupTutorialOverrideCardItemId>b__78_1(IDeckCard c) { }

		[NullableContext(0)]
		internal int <SetupTutorialOverrideCardItemId>b__78_11(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__78_2(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__78_3(IDeckCard c) { }

		[NullableContext(0)]
		internal int <SetupTutorialOverrideCardItemId>b__78_6(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		[Nullable(0)]
		public DeckBuilderWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard leaderCard; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDeckCard, Boolean> condition; //Field offset: 0x20

		public <>c__DisplayClass78_0() { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <SetupTutorialOverrideCardItemId>b__4(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__8(IDeckCard c) { }

		[NullableContext(0)]
		internal int <SetupTutorialOverrideCardItemId>b__9(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_1
	{
		public bool isAnyPromote; //Field offset: 0x10
		public int minLevelUpPrice; //Field offset: 0x14
		[Nullable(0)]
		public IDeckCard bestGod; //Field offset: 0x18
		[Nullable(0)]
		public <>c__DisplayClass78_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass78_1() { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__5(IDeckCard c) { }

		internal bool <SetupTutorialOverrideCardItemId>b__7(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_2
	{
		public int minFoilPrice; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard bestFoil; //Field offset: 0x18
		[Nullable(0)]
		public <>c__DisplayClass78_0 CS$<>8__locals2; //Field offset: 0x20

		public <>c__DisplayClass78_2() { }

		[NullableContext(0)]
		internal bool <SetupTutorialOverrideCardItemId>b__10(IDeckCard c) { }

		internal bool <SetupTutorialOverrideCardItemId>b__12(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <SetupTutorialOverrideCardItemIdInCollection>d__80 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public DeckBuilderWindow <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDeckCard, Boolean> condition; //Field offset: 0x28
		[Nullable(0)]
		public string tutorialOverrideId; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupTutorialOverrideCardItemIdInDeck>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public DeckBuilderWindow <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDeckCard, Boolean> condition; //Field offset: 0x28
		[Nullable(0)]
		public string tutorialOverrideId; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SwapCardsAsync>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ICardBase card1; //Field offset: 0x18
		[Nullable(0)]
		public DeckBuilderWindow <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		public CardUI card2; //Field offset: 0x30
		[Nullable(0)]
		private string <swapCardId>5__2; //Field offset: 0x38
		private bool <simpleDeck>5__3; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string OverrideCardItemIdCardForFoil = "Card.DeckBuilder.TutorialCardForFoil"; //Field offset: 0x0
	private const string OverrideCardItemIdRareCard = "Card.DeckBuilder.TutorialRareCard"; //Field offset: 0x0
	private const string OverrideCardItemIdCardGod = "Card.DeckBuilder.TutorialCardGod"; //Field offset: 0x0
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x120
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x128
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x130
	[SerializeField]
	private DecksPanel decksPanel; //Field offset: 0x138
	[SerializeField]
	private LayoutElement decksPanelLayoutElement; //Field offset: 0x140
	[SerializeField]
	private RectTransform decksBlockRect; //Field offset: 0x148
	[SerializeField]
	private CardCollectionPanel cardCollectionPanel; //Field offset: 0x150
	[SerializeField]
	private CanvasGroup buttonsBarCanvasGroup; //Field offset: 0x158
	[SerializeField]
	private PositionPanel positionPanel; //Field offset: 0x160
	[SerializeField]
	private GameObject attackState; //Field offset: 0x168
	[SerializeField]
	private GameObject defendState; //Field offset: 0x170
	[SerializeField]
	private GameObject positionState; //Field offset: 0x178
	[SerializeField]
	private GameObject selectModeState; //Field offset: 0x180
	[SerializeField]
	private RectTransform godsPreviewInfoButton; //Field offset: 0x188
	[SerializeField]
	private RectTransform decksRect; //Field offset: 0x190
	[SerializeField]
	private RectTransform decksDynamicScrollRect; //Field offset: 0x198
	[SerializeField]
	private float normalDecksHeight; //Field offset: 0x1A0
	[SerializeField]
	private float godsDecksHeight; //Field offset: 0x1A4
	[SerializeField]
	private float decksPanelHeight; //Field offset: 0x1A8
	[SerializeField]
	private float decksPanelPositionHeight; //Field offset: 0x1AC
	[SerializeField]
	private float decksPanelGodsDeltaHeight; //Field offset: 0x1B0
	[SerializeField]
	private float decksBlockTop; //Field offset: 0x1B4
	[SerializeField]
	private float decksBlockPositionTop; //Field offset: 0x1B8
	private IFeatureDecks _featureDecks; //Field offset: 0x1C0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1C8
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1D0
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x1D8
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1E0
	private IFeatureGods _featureGods; //Field offset: 0x1E8
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x1F0
	private IFeatureFoil _featureFoil; //Field offset: 0x1F8
	private bool _isGods; //Field offset: 0x200
	private IDeckCard _useCard; //Field offset: 0x208
	private bool _isEquipState; //Field offset: 0x210
	private IDeckCard _deckCardSelected; //Field offset: 0x218
	private CardInfoPopUp _hiddenCardInfoPopUp; //Field offset: 0x220
	private bool _isCardTapSubscribe; //Field offset: 0x228
	private bool _tutorialScrolling; //Field offset: 0x229
	private int _selectDeckIndex; //Field offset: 0x22C
	private Vector2 _decksDynamicScrollRectAnchoredPosition; //Field offset: 0x230

	public string DeckSid
	{
		 get { } //Length: 80
	}

	public int SelectDeckIndex
	{
		 get { } //Length: 8
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DeckBuilderWindow() { }

	[CompilerGenerated]
	private void <OnApplyDeck>b__60_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void CheckTutorialUpToFirstCard() { }

	public string get_DeckSid() { }

	public int get_SelectDeckIndex() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnApplyDeck() { }

	private void OnAscension(IDeckCard deckCard) { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public virtual void OnBack() { }

	private void OnCardsChanged() { }

	private void OnCardTap(CardUI cardUi) { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	private void OnDisableUseState(CardCollectionPanel cardCollection) { }

	private void OnEquip(IDeckCard deckCard) { }

	private void OnEvolve(IDeckCard deckCard) { }

	public void OnGodsPreviewInfoTap() { }

	private void OnLevelUp(IDeckCard deckCard) { }

	protected virtual void OnOpen() { }

	private void OnSelectedDeckChanged(int deckIndex) { }

	private void OnShardsChanged() { }

	private void OnStepStart(IFeatureTutorialStep step) { }

	private void OnUnEquip(IDeckCard deckCard) { }

	private void OnUpdateScroll() { }

	private void OnUpgradeSkills(IDeckCard deckCard) { }

	public virtual void OnVisible() { }

	private void OpenTriggers() { }

	public void ResetSelectDeckIndex() { }

	private void ResetState() { }

	protected virtual void ResetWindow() { }

	private void SetEquipState(bool isEquipState, IDeckCard deckCard = null) { }

	private void SetupTutorialOverrideCardItemId() { }

	[AsyncStateMachine(typeof(<SetupTutorialOverrideCardItemIdInCollection>d__80))]
	private UniTask SetupTutorialOverrideCardItemIdInCollection(Func<IDeckCard, Boolean> condition, string tutorialOverrideId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SetupTutorialOverrideCardItemIdInDeck>d__79))]
	private UniTask SetupTutorialOverrideCardItemIdInDeck(Func<IDeckCard, Boolean> condition, string tutorialOverrideId, CancellationToken token) { }

	private void SwapCards(ICardBase card1, CardUI card2) { }

	[AsyncStateMachine(typeof(<SwapCardsAsync>d__74))]
	private UniTask SwapCardsAsync(ICardBase card1, CardUI card2, CancellationToken token) { }

	private void TutorialUpToFirstCard(IFeatureTutorialStep step) { }

	private void UpToFirstCard(string id) { }

}

