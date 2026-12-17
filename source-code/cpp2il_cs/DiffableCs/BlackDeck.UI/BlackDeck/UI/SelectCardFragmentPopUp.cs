namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectCardFragmentPopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CardFragmentItem, Boolean> <>9__60_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ApplyFilters>b__60_0(CardFragmentItem i) { }

	}

	[CompilerGenerated]
	private struct <RequestFragmentsHelpAsync>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SelectCardFragmentPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ScrollDelay>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public SelectCardFragmentPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private RectTransform scrollContentRect; //Field offset: 0x118
	[SerializeField]
	private RectTransform scrollRect; //Field offset: 0x120
	[SerializeField]
	private RectTransform scrollTopArrowRect; //Field offset: 0x128
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x130
	[SerializeField]
	private GridLayoutGroup gridLayoutGroup; //Field offset: 0x138
	[SerializeField]
	[Space]
	private CanvasGroup descriptionPanelCanvasGroup; //Field offset: 0x140
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x148
	[SerializeField]
	[Space]
	private CanvasGroup legendarySundayPanelCanvasGroup; //Field offset: 0x150
	[SerializeField]
	private TMP_Text legendarySundayDescriptionText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text legendarySundayTimerText; //Field offset: 0x160
	[SerializeField]
	private ScaleAnim legendarySundayIconGlowAnimation; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GameObject noItemsPanel; //Field offset: 0x170
	[SerializeField]
	[Space]
	private SwapStateButton cardSortButton; //Field offset: 0x178
	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp; //Field offset: 0x180
	[SerializeField]
	[Space]
	private FilterStateButton filterStateButton; //Field offset: 0x188
	[SerializeField]
	private FilterSparringPitCardPopUp filterPopUp; //Field offset: 0x190
	private IConfig _config; //Field offset: 0x198
	private ILocalization _localization; //Field offset: 0x1A0
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x1A8
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1B0
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x1B8
	private IFeatureTimer _featureTimer; //Field offset: 0x1C0
	private IFeatureRank _featureRank; //Field offset: 0x1C8
	private CardFragmentItem _selectedItem; //Field offset: 0x1D0
	private readonly List<CardFragmentItem> _cardFragmentItems; //Field offset: 0x1D8
	private CardsSortType _cardsSortType; //Field offset: 0x1E0
	private CardFilter _cardFilter; //Field offset: 0x1E4
	private readonly string _fragmentShardFormat; //Field offset: 0x1F8
	private readonly string _cardSpriteFormat; //Field offset: 0x200
	private int _rareLimit; //Field offset: 0x208
	private int _epicLimit; //Field offset: 0x20C
	private int _legendaryLimit; //Field offset: 0x210
	private readonly float _baseScrollOffsetTop; //Field offset: 0x214
	private readonly float _legendarySundayScrollOffsetTop; //Field offset: 0x218
	private readonly int _defaultGridTopPadding; //Field offset: 0x21C
	private readonly int _legendarySundayGridTopPadding; //Field offset: 0x220
	private readonly float _baseTopArrowOffsetY; //Field offset: 0x224
	private readonly float _legendarySundayTopArrowOffsetY; //Field offset: 0x228
	private readonly string _localizeKey; //Field offset: 0x230

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SelectCardFragmentPopUp() { }

	private void ApplyFilters() { }

	private void DataEventGuildLegendarySundayChangedHandler(IEventBase eventBase) { }

	public virtual WindowType get_WindowType() { }

	private void OnCardFragmentSelected(CardFragmentItem selectedItem) { }

	private void OnCardTypeChanged(CardTypes cardType) { }

	public void OnConfirmRequestTap() { }

	public virtual void OnCreate() { }

	private void OnFilterChanged(CardFilter cardFilter) { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	protected virtual void OnOpen() { }

	private void OnSortSwitcherChanged(int sortTypeValue) { }

	private void OnSortSwitcherPopUpClose() { }

	public void OnSortTap() { }

	private void OnTimerUpdated() { }

	[AsyncStateMachine(typeof(<RequestFragmentsHelpAsync>d__49))]
	private UniTaskVoid RequestFragmentsHelpAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollDelay>d__61))]
	private UniTask ScrollDelay(CancellationToken token) { }

	private void Setup() { }

	private int SortComparison(CardFragmentItem item1, CardFragmentItem item2) { }

	private void SortItems() { }

	private void UpdateCardSortButton() { }

	private void UpdateFilterButton() { }

}

