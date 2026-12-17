namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectedPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SelectedPanelElement, CardUI> <>9__53_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<SelectedPanelElement, Boolean> <>9__70_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<SelectedPanelElement, ICardBase> <>9__70_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<SelectedPanelElement, Boolean> <>9__72_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<SelectedPanelElement, Int32> <>9__77_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<SelectedPanelElement, Boolean> <>9__78_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<SelectedPanelElement> <>9__81_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal CardUI <get_CardsSelected>b__53_0(SelectedPanelElement element) { }

		[NullableContext(0)]
		internal bool <GetEmptyElement>b__72_0(SelectedPanelElement element) { }

		[NullableContext(0)]
		internal bool <GetNotEmptyCount>b__78_0(SelectedPanelElement element) { }

		[NullableContext(0)]
		internal bool <GetSelectedCards>b__70_0(SelectedPanelElement element) { }

		[NullableContext(0)]
		internal ICardBase <GetSelectedCards>b__70_1(SelectedPanelElement element) { }

		[NullableContext(0)]
		internal int <GetSelectedCount>b__77_0(SelectedPanelElement element) { }

		internal bool <MoveElements>b__81_0(SelectedPanelElement element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		[Nullable(0)]
		public IDeckCard dataCard; //Field offset: 0x10
		[Nullable(0)]
		public SelectedPanel <>4__this; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		[NullableContext(0)]
		internal bool <CheckSelectedCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_1
	{
		[Nullable(0)]
		public IDeckCard c; //Field offset: 0x10

		public <>c__DisplayClass63_1() { }

		[NullableContext(0)]
		internal bool <CheckSelectedCard>b__1(SelectedPanelElement e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		[Nullable(0)]
		public CardUI tappedCard; //Field offset: 0x10

		public <>c__DisplayClass65_0() { }

		[NullableContext(0)]
		internal bool <SetSelectedCard>b__0(SelectedPanelElement e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public ICardBase cardBase; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		[NullableContext(0)]
		internal bool <FindCard>b__0(SelectedPanelElement element) { }

	}

	[CompilerGenerated]
	private struct <Upgrade>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SelectedPanel <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<SelectedPanel> OnCardSelected; //Field offset: 0x0
	[SerializeField]
	private CanvasGroup levelUpState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup rarityState; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup skillsState; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup traitState; //Field offset: 0x48
	[SerializeField]
	private BigAlertPanel bigAlertPanel; //Field offset: 0x50
	[SerializeField]
	private GameObject statsState; //Field offset: 0x58
	[SerializeField]
	private GameObject strengthParamState; //Field offset: 0x60
	[SerializeField]
	private GameObject skillUpgradeState; //Field offset: 0x68
	[SerializeField]
	private GameObject converterState; //Field offset: 0x70
	[SerializeField]
	private UpgradeLevelPanel upgradeLevelPanel; //Field offset: 0x78
	[SerializeField]
	private RarityPanel rarityPanel; //Field offset: 0x80
	[SerializeField]
	private CardSkillsPanel skillsPanel; //Field offset: 0x88
	[SerializeField]
	private TraitIcon traitIcon; //Field offset: 0x90
	[SerializeField]
	private TraitIcon nextTraitIcon; //Field offset: 0x98
	[SerializeField]
	private ConverterPanel converterPanel; //Field offset: 0xA0
	[SerializeField]
	private ConverterParamPanel converterParamPanel; //Field offset: 0xA8
	[SerializeField]
	private CardUI cardMain; //Field offset: 0xB0
	[SerializeField]
	private TMP_Text selectedText; //Field offset: 0xB8
	[SerializeField]
	private StatParam levelUpStrengthParam; //Field offset: 0xC0
	[SerializeField]
	private StatParam maxLevelParam; //Field offset: 0xC8
	[SerializeField]
	private StatParam levelParam; //Field offset: 0xD0
	[SerializeField]
	private StatParam strengthParam; //Field offset: 0xD8
	[SerializeField]
	private StatParam traitSkillLevelParam; //Field offset: 0xE0
	[SerializeField]
	private CoinButton button; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text buttonNormalLabelText; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text buttonDisabledLabelText; //Field offset: 0xF8
	[SerializeField]
	private GameObject buttonRewardPanel; //Field offset: 0x100
	[SerializeField]
	private TMP_Text buttonRewardPanelText; //Field offset: 0x108
	[SerializeField]
	private ScrollRect selectedCardsScroll; //Field offset: 0x110
	[SerializeField]
	private RectTransform selectedCardsScrollContent; //Field offset: 0x118
	[SerializeField]
	private GameObject scrollHintLeft; //Field offset: 0x120
	[SerializeField]
	private GameObject scrollHintRight; //Field offset: 0x128
	[SerializeField]
	private int visibleCardCount; //Field offset: 0x130
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0x138
	private IFeatureCardEvolve _featureCardEvolve; //Field offset: 0x140
	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade; //Field offset: 0x148
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x150
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x158
	private IFeatureCardConverter _featureCardConverter; //Field offset: 0x160
	private IFeatureFastSacrifice _featureFastSacrifice; //Field offset: 0x168
	private IAssets _assetsManager; //Field offset: 0x170
	private UsedState _state; //Field offset: 0x178
	private int _cardCount; //Field offset: 0x17C
	private int _cardRank; //Field offset: 0x180
	private int _maxCardCount; //Field offset: 0x184
	private readonly List<SelectedPanelElement> _selectedElements; //Field offset: 0x188
	private UniTask _upgrade; //Field offset: 0x190
	private bool _cardsSelectedCreated; //Field offset: 0x1A0
	private string _selectedElementTag; //Field offset: 0x1A8

	public static event Action<SelectedPanel> OnCardSelected
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public List<CardUI> CardsSelected
	{
		 get { } //Length: 288
	}

	public SelectedPanel() { }

	[CompilerGenerated]
	public static void add_OnCardSelected(Action<SelectedPanel> value) { }

	private void CheckScroll(bool isSelect) { }

	public bool CheckSelectedCard(CardDynamicElement card) { }

	private SelectedPanelElement CreateEmptyElement() { }

	private void EnableScroll(bool isEnable) { }

	private SelectedPanelElement FindCard(ICardBase cardBase) { }

	private SelectedPanelElement FindResourceElement(IResourceItem resourceItem) { }

	public List<CardUI> get_CardsSelected() { }

	private SelectedPanelElement GetEmptyElement() { }

	private int GetNotEmptyCount() { }

	private List<ICardBase> GetSelectedCards() { }

	private int GetSelectedCount() { }

	private void MoveElements() { }

	public void OnButtonTap() { }

	public virtual void OnCreate() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	public void Refresh() { }

	[CompilerGenerated]
	public static void remove_OnCardSelected(Action<SelectedPanel> value) { }

	private void RemoveSlot(SelectedPanelElement element) { }

	public virtual void ResetElement() { }

	private void SetCoinPrice(int price) { }

	public void SetConverterState(bool isConverterState) { }

	public void SetEvolveState(bool isEvolveState) { }

	public void SetLevelUpState(bool isLevelUpState) { }

	public void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null) { }

	public void SetSelectedCard(ICardBase cardBase, bool isSelected, CardUI tappedCard = null) { }

	private void SetState(UsedState state) { }

	public void SetTraitifyState(bool isTraitifyState) { }

	public void Setup(ICardBase cardBase) { }

	public void SetUpgradeSkillsState(bool isUpgradeSkillsState) { }

	private void UpdateSelected() { }

	[AsyncStateMachine(typeof(<Upgrade>d__68))]
	private UniTask Upgrade() { }

}

