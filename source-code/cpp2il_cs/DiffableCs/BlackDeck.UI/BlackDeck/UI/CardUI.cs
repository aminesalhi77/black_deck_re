namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUI : PoolElement
{
	[CompilerGenerated]
	private sealed class <Shake>d__170 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CardUI <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <Shake>d__170(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal class CardDisabledStateGameObject
	{
		public CardDisabledState state; //Field offset: 0x10
		[Nullable(1)]
		public GameObject stateObject; //Field offset: 0x18

		public CardDisabledStateGameObject() { }

	}

	[CompilerGenerated]
	private static Action<CardUI> OnCardTap; //Field offset: 0x0
	private const float FadeDuration = 0.3; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<CardUI> OnCardUnselectTap; //Field offset: 0x8
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x50
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x60
	[SerializeField]
	[Space]
	protected CardFakeUI cardFakeUI; //Field offset: 0x68
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x70
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x78
	[SerializeField]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x80
	[SerializeField]
	private CardHpBar cardHpBar; //Field offset: 0x88
	[SerializeField]
	private ArtifactsPictogram artifactsPictogram; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject cardActiveState; //Field offset: 0x98
	[SerializeField]
	private GameObject cardInactiveState; //Field offset: 0xA0
	[SerializeField]
	private GameObject starsState; //Field offset: 0xA8
	[SerializeField]
	private GameObject levelTextState; //Field offset: 0xB0
	[SerializeField]
	protected GameObject powerState; //Field offset: 0xB8
	[SerializeField]
	protected GameObject attackTypeState; //Field offset: 0xC0
	[SerializeField]
	private GameObject rarityFrameState; //Field offset: 0xC8
	[SerializeField]
	private GameObject usedInDecksState; //Field offset: 0xD0
	[SerializeField]
	private GameObject usedInDecksNumbersState; //Field offset: 0xD8
	[SerializeField]
	private GameObject selectedState; //Field offset: 0xE0
	[SerializeField]
	protected GameObject newLabelState; //Field offset: 0xE8
	[SerializeField]
	private GameObject fractionState; //Field offset: 0xF0
	[SerializeField]
	private GameObject unitTypeState; //Field offset: 0xF8
	[SerializeField]
	private GameObject foilState; //Field offset: 0x100
	[SerializeField]
	private GameObject classState; //Field offset: 0x108
	[SerializeField]
	[Space]
	private GameObject cardSkinsState; //Field offset: 0x110
	[SerializeField]
	private TMP_Text cardSkinsCountText; //Field offset: 0x118
	[SerializeField]
	[Space]
	private GameObject traitState; //Field offset: 0x120
	[SerializeField]
	private FoilCardIcon foilCardIcon; //Field offset: 0x128
	[SerializeField]
	private DownloadImage classIcon; //Field offset: 0x130
	[SerializeField]
	private TraitIcon traitIcon; //Field offset: 0x138
	[SerializeField]
	private GameObject artifactsPictogramState; //Field offset: 0x140
	[SerializeField]
	private GameObject countState; //Field offset: 0x148
	[SerializeField]
	private GameObject unselectButtonState; //Field offset: 0x150
	[SerializeField]
	private GameObject deadState; //Field offset: 0x158
	[SerializeField]
	[Space]
	private TMP_Text usedInDecksText; //Field offset: 0x160
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x168
	[SerializeField]
	private DefaultButton button; //Field offset: 0x170
	[SerializeField]
	private EmptyCard emptyCard; //Field offset: 0x178
	[SerializeField]
	[Space]
	private Image deckImage; //Field offset: 0x180
	[SerializeField]
	private Sprite deckNormalSprite; //Field offset: 0x188
	[SerializeField]
	private Sprite deckActiveSprite; //Field offset: 0x190
	[SerializeField]
	private DownloadImage disabledOtherFactionIcon; //Field offset: 0x198
	[SerializeField]
	private DownloadImage alreadyAttackedIcon; //Field offset: 0x1A0
	[SerializeField]
	protected GameObject disabledState; //Field offset: 0x1A8
	[SerializeField]
	private TutorialCardDeckBuilderItem tutorialItem; //Field offset: 0x1B0
	[SerializeField]
	private CardDisabledStateGameObject[] disabledStates; //Field offset: 0x1B8
	protected IFeatureCardCollection FeatureCardCollection; //Field offset: 0x1C0
	protected IFeatureGods FeatureGods; //Field offset: 0x1C8
	private IFeatureDecks _featureDecks; //Field offset: 0x1D0
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x1D8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x1E0
	private IFeatureRank _featureRank; //Field offset: 0x1E8
	private IAbilityCard _abilityCard; //Field offset: 0x1F0
	private IEvolveCard _evolveCard; //Field offset: 0x1F8
	private IExpCard _expCard; //Field offset: 0x200
	private IResourceItem _resourceItem; //Field offset: 0x208
	private bool _isGods; //Field offset: 0x210
	private bool _isUsedEquipState; //Field offset: 0x211
	private bool _isOnlyVisibleState; //Field offset: 0x212
	private bool _isShakePlay; //Field offset: 0x213
	private Tween _shakeTween; //Field offset: 0x218
	private Tween _canvasGroupTween; //Field offset: 0x220
	private bool _isCollection; //Field offset: 0x228
	private bool _isUnitTypeState; //Field offset: 0x229
	private string _tutorialOverrideId; //Field offset: 0x230
	private int _selectDeckNumber; //Field offset: 0x238
	[CompilerGenerated]
	private ICardBase <CardBase>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[Nullable(2)]
	private IDeckCard <DeckCard>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private bool <IsUsedInDecksState>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private bool <IsUsedInDecksNumbersState>k__BackingField; //Field offset: 0x251
	[CompilerGenerated]
	private bool <IsHideState>k__BackingField; //Field offset: 0x252
	[CompilerGenerated]
	private CardDisabledState <DisabledState>k__BackingField; //Field offset: 0x254
	[CompilerGenerated]
	private string <DisabledOtherFaction>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private string <DeckName>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private List<String> <UsedInDecksNumbers>k__BackingField; //Field offset: 0x270

	public static event Action<CardUI> OnCardTap
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public static event Action<CardUI> OnCardUnselectTap
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public private ICardBase CardBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[Nullable(2)]
	public private IDeckCard DeckCard
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 16
	}

	public string DeckName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private string DisabledOtherFaction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CardDisabledState DisabledState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IEvolveCard EvolveCard
	{
		 get { } //Length: 8
	}

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsCollection
	{
		 get { } //Length: 8
	}

	public bool IsDeckCard
	{
		 get { } //Length: 16
	}

	public private bool IsHideState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public bool IsSelectedState
	{
		 get { } //Length: 28
	}

	public private bool IsUsedInDecksNumbersState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsUsedInDecksState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public IResourceItem ResourceItem
	{
		 get { } //Length: 8
	}

	public int SelectDeckNumber
	{
		 get { } //Length: 8
	}

	public string TutorialOverrideId
	{
		 get { } //Length: 8
	}

	public List<String> UsedInDecksNumbers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CardUI() { }

	[CompilerGenerated]
	private void <ShakeAnim>b__171_0() { }

	[CompilerGenerated]
	private void <ShakeAnim>b__171_1() { }

	[CompilerGenerated]
	private void <ShakeAnim>b__171_2() { }

	[CompilerGenerated]
	private void <ShakeAnim>b__171_3() { }

	[CompilerGenerated]
	public static void add_OnCardTap(Action<CardUI> value) { }

	[CompilerGenerated]
	public static void add_OnCardUnselectTap(Action<CardUI> value) { }

	public void AddRemoveUsedInDeck(bool isAdd, string deckId = null) { }

	private void AddToDeck(string deckId = null) { }

	public void AnimPlay() { }

	public void CardTap() { }

	protected override void DisabledStateSetActive(bool isActive) { }

	[CompilerGenerated]
	public ICardBase get_CardBase() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IDeckCard get_DeckCard() { }

	[CompilerGenerated]
	public string get_DeckName() { }

	[CompilerGenerated]
	public string get_DisabledOtherFaction() { }

	[CompilerGenerated]
	public CardDisabledState get_DisabledState() { }

	public IEvolveCard get_EvolveCard() { }

	[CompilerGenerated]
	public int get_Index() { }

	public bool get_IsCollection() { }

	public bool get_IsDeckCard() { }

	[CompilerGenerated]
	public bool get_IsHideState() { }

	public bool get_IsSelectedState() { }

	[CompilerGenerated]
	public bool get_IsUsedInDecksNumbersState() { }

	[CompilerGenerated]
	public bool get_IsUsedInDecksState() { }

	public IResourceItem get_ResourceItem() { }

	public int get_SelectDeckNumber() { }

	public string get_TutorialOverrideId() { }

	[CompilerGenerated]
	public List<String> get_UsedInDecksNumbers() { }

	public string GetFullCardId() { }

	public bool IsEmpty() { }

	private bool IsUsedInAnyDeck() { }

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck) { }

	public virtual void OnCreate() { }

	public void OnEquipTap() { }

	private void OnGodsCardChanged(IDeckCard deckCard) { }

	public void OnPressedTap() { }

	public void OnUnselectTap() { }

	public void OpenInfoPopUp(CardInfoViewMode viewMode, bool inDeckBuilder = false, List<IDeckCard> cards = null, bool checkEquipHero = false, IReadOnlyList<String> checkEquipTags = null, bool checkUnEquipHero = true) { }

	[CompilerGenerated]
	public static void remove_OnCardTap(Action<CardUI> value) { }

	[CompilerGenerated]
	public static void remove_OnCardUnselectTap(Action<CardUI> value) { }

	private void RemovedFromDeck(string deckId = null) { }

	public virtual void ResetElement() { }

	public void ResetUsedInDeck(bool isResetVisible = true) { }

	[CompilerGenerated]
	private void set_CardBase(ICardBase value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_DeckCard(IDeckCard value) { }

	[CompilerGenerated]
	public void set_DeckName(string value) { }

	[CompilerGenerated]
	private void set_DisabledOtherFaction(string value) { }

	[CompilerGenerated]
	private void set_DisabledState(CardDisabledState value) { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	[CompilerGenerated]
	private void set_IsHideState(bool value) { }

	[CompilerGenerated]
	private void set_IsUsedInDecksNumbersState(bool value) { }

	[CompilerGenerated]
	private void set_IsUsedInDecksState(bool value) { }

	[CompilerGenerated]
	public void set_UsedInDecksNumbers(List<String> value) { }

	[NullableContext(2)]
	protected override void SetCardSprite(string id) { }

	public void SetDisabledOtherFaction(string disabledOtherFaction) { }

	public override void SetDisabledState(CardDisabledState state) { }

	public void SetEmptyCardBackground(int starCount) { }

	public void SetHide(bool isHide) { }

	public void SetHideState(bool isHideState) { }

	public void SetIndex(int index) { }

	public void SetLevelText(string text) { }

	public void SetOnlyVisibleState(bool isVisible = true) { }

	public void SetSelectDeckNumber(int selectDeckNumber) { }

	public void SetSelectedState(bool isSelectedState) { }

	public void SetTutorialOverrideId(string tutorialOverrideId) { }

	public override void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false) { }

	public void SetUsedEquipState(bool isUsedEquipState) { }

	public void SetUsedInDecksNumbersState(bool isUsedInDecksNumbersState) { }

	public void SetUsedInDecksState(bool isUsedInDecksState) { }

	[IteratorStateMachine(typeof(<Shake>d__170))]
	private IEnumerator Shake() { }

	private void ShakeAnim() { }

	private void StartShake() { }

	private void StopAnimations() { }

	private void TryUnsubscribe() { }

	private void UpdateAbilityCard() { }

	private void UpdateButton() { }

	public void UpdateCardData() { }

	protected override void UpdateDataDeckCard() { }

	private void UpdateEvolveCard() { }

	private void UpdateExpCard() { }

	private void UpdateResourceItem() { }

	public void UpdateUsedInDecks(bool isVisibleNumbers = true) { }

}

