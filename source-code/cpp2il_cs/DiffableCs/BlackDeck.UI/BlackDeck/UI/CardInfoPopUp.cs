namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardInfoPopUp : BaseWindow, ICardInfoPopUp, ISubWindow, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__108_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__114_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__115_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetCurrentDeckCards>b__114_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <GetTopDeckBuilder>b__115_0(IBaseWindow w) { }

		internal void <OnFragmentSummonTap>b__108_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public CardInfoViewMode findViewMode; //Field offset: 0x10

		public <>c__DisplayClass79_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(ViewModeSettings h) { }

	}

	[CompilerGenerated]
	private struct <AutoEquipAndSkillsUpdateDelay>d__91 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public CardInfoPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal class ViewModeSettings
	{
		public CardInfoViewMode mode; //Field offset: 0x10
		public float height; //Field offset: 0x14
		public float verticalOffset; //Field offset: 0x18

		public ViewModeSettings() { }

	}

	[CompilerGenerated]
	private static Action<IDeckCard> OnEquip; //Field offset: 0x0
	private const float MaxButtonScaleY = 1; //Field offset: 0x0
	private const float ButtonAnimTime = 0.1; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<IDeckCard> OnUnEquip; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<IDeckCard> OnLevelUp; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<IDeckCard> OnEvolve; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<IDeckCard> OnAscension; //Field offset: 0x20
	[Header("Unique")]
	[SerializeField]
	private CardInfoPanelDynamicGrid cardInfoPanelDynamicGrid; //Field offset: 0x118
	[SerializeField]
	private GodsCardInfoPanelDynamicGrid godsCardInfoPanelDynamicGrid; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private GameObject equipState; //Field offset: 0x130
	[SerializeField]
	private GameObject unEquipState; //Field offset: 0x138
	[SerializeField]
	private GameObject equipUnEquipButtonState; //Field offset: 0x140
	[SerializeField]
	private GameObject actionPanelState; //Field offset: 0x148
	[SerializeField]
	private GameObject cardsBGState; //Field offset: 0x150
	[SerializeField]
	private GameObject godsBGState; //Field offset: 0x158
	[SerializeField]
	private GameObject bottomLineBlackState; //Field offset: 0x160
	[SerializeField]
	private GameObject godsNotCollectedState; //Field offset: 0x168
	[SerializeField]
	private CardUpgradeButtonsPanel upgradeButtonsPanel; //Field offset: 0x170
	[SerializeField]
	private RectTransform closeButtonRect; //Field offset: 0x178
	[SerializeField]
	private PageHorizontalEffectScroll scroll; //Field offset: 0x180
	[SerializeField]
	private RectTransform contentRectTransform; //Field offset: 0x188
	[SerializeField]
	private ViewModeSettings[] settings; //Field offset: 0x190
	[SerializeField]
	[Space]
	private FragmentSummonButtonsPanel fragmentSummonButtonsPanel; //Field offset: 0x198
	[SerializeField]
	private BattleCardEffectInfoPanel battleCardEffectInfoPanel; //Field offset: 0x1A0
	[SerializeField]
	private GameObject fragmentPanelState; //Field offset: 0x1A8
	[SerializeField]
	private FragmentSummonTransitionPanel fragmentTransitionPanel; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text godsNotCollectedText; //Field offset: 0x1B8
	[SerializeField]
	[Space]
	private GameObject codexTabsState; //Field offset: 0x1C0
	[SerializeField]
	private GameObject levelCapTabState; //Field offset: 0x1C8
	[SerializeField]
	private TabsPanel codexTabsPanel; //Field offset: 0x1D0
	[SerializeField]
	private GameObject tabInfoState; //Field offset: 0x1D8
	[SerializeField]
	private TMP_Text tabInfotext; //Field offset: 0x1E0
	private IFeatureDecks _featureDecks; //Field offset: 0x1E8
	private IFeatureGods _featureGods; //Field offset: 0x1F0
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x1F8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x200
	private IFeatureFoil _featureFoil; //Field offset: 0x208
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x210
	private IFeatureTutorial _featureTutorial; //Field offset: 0x218
	private IFeatureSummon _featureSummon; //Field offset: 0x220
	private IDeckCard _deckCard; //Field offset: 0x228
	private CardInfoViewMode _viewMode; //Field offset: 0x230
	private bool _isGods; //Field offset: 0x234
	private bool _inDeckBuilder; //Field offset: 0x235
	private List<IDeckCard> _cards; //Field offset: 0x238
	private int _currentPage; //Field offset: 0x240
	private bool _isCardCollections; //Field offset: 0x244
	private bool _isShowReward; //Field offset: 0x245
	private bool _isAfterOpen; //Field offset: 0x246
	private bool _isSupportGods; //Field offset: 0x247
	private Tween _buttonsAnimation; //Field offset: 0x248
	private Tween _closeButtonAnimation; //Field offset: 0x250
	private float _targetButtonScaleY; //Field offset: 0x258
	private bool _checkEquipHero; //Field offset: 0x25C
	private bool _checkUnEquipHero; //Field offset: 0x25D
	private IReadOnlyList<String> _checkEquipTags; //Field offset: 0x260
	private bool _isTopPanelNotNull; //Field offset: 0x268
	private CardInfoPage _tabPage; //Field offset: 0x26C
	private int _lastUpdatePage; //Field offset: 0x270

	public static event Action<IDeckCard> OnAscension
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<IDeckCard> OnEquip
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public static event Action<IDeckCard> OnEvolve
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<IDeckCard> OnLevelUp
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<IDeckCard> OnUnEquip
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public IBattleCard BattleCardData
	{
		 get { } //Length: 28
	}

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.ScreenShowAnalytics
	{
		private get { } //Length: 1388
	}

	public override IDeckCard DeckCard
	{
		 get { } //Length: 8
	}

	public override CardInfoViewMode ViewMode
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardInfoPopUp() { }

	[CompilerGenerated]
	public static void add_OnAscension(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void add_OnEquip(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void add_OnEvolve(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void add_OnLevelUp(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void add_OnUnEquip(Action<IDeckCard> value) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	[AsyncStateMachine(typeof(<AutoEquipAndSkillsUpdateDelay>d__91))]
	private UniTaskVoid AutoEquipAndSkillsUpdateDelay(CancellationToken token) { }

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics() { }

	public IBattleCard get_BattleCardData() { }

	public override IDeckCard get_DeckCard() { }

	public override CardInfoViewMode get_ViewMode() { }

	public virtual WindowType get_WindowType() { }

	private List<IDeckCard> GetCurrentDeckCards() { }

	private DeckBuilderWindow GetTopDeckBuilder() { }

	public virtual void Hide(bool animated = true) { }

	public void OnAscensionTap() { }

	public virtual void OnBack() { }

	private void OnCardDestroyed(string id) { }

	protected virtual void OnClose() { }

	private void OnCodexTabSelected(TabInfo tabInfo) { }

	public virtual void OnCreate() { }

	public static void OnEquipInvoke(IDeckCard deckCard) { }

	public void OnEquipTap() { }

	public void OnEvolveTap() { }

	public void OnFragmentSummonTap() { }

	public void OnGodsGetTap() { }

	public void OnGoFragmentSummonTap() { }

	public void OnLevelUpTap() { }

	public void OnMakeFoilTap() { }

	private void OnPageChanged(int page) { }

	public void OnPromoteTap() { }

	private void OnScrollChangeEnd() { }

	private void OnScrollChangeStart() { }

	public void OnTraitTap() { }

	public void OnUnEquipTap() { }

	public virtual void OnVisible() { }

	private void Refresh() { }

	private void RefreshTopPanel() { }

	[CompilerGenerated]
	public static void remove_OnAscension(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void remove_OnEquip(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void remove_OnEvolve(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void remove_OnLevelUp(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public static void remove_OnUnEquip(Action<IDeckCard> value) { }

	private void Reset() { }

	private void ResetButtonsAnimation() { }

	protected virtual void ResetWindow() { }

	private void SetCurrentPage(int page) { }

	protected void SetShowReward(bool value) { }

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode, bool inDeckBuilder = false, List<IDeckCard> cards = null, CardInfoPage tabPage = 0, bool checkEquipHero = false, IReadOnlyList<String> checkEquipTags = null, bool checkUnEquipHero = true) { }

	public void Setup(IBattleCard battleCard, CardInfoViewMode viewMode, int altarHealth) { }

	public void ShowReward() { }

	private void UpdateAutoEquipAndSkills() { }

	private void UpdateCardData() { }

	private void UpdateCardVisualState() { }

}

