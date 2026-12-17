namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SummonWindow : BaseWindowWithData<SummonWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Comparison<IConfigCard> <>9__90_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnTabSelected>b__90_0(IConfigCard x, IConfigCard y) { }

	}

	[CompilerGenerated]
	private struct <OnSummonAsync>d__101 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SummonWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataEventSummon eventData; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSummonChip3dAsync>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SummonWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataEventSummon eventData; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <UpdateFeaturedTabAfterSecond>d__96 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SummonWindow <>4__this; //Field offset: 0x20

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
		public <UpdateFeaturedTabAfterSecond>d__96(int <>1__state) { }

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

	public static bool SummonComplete; //Field offset: 0x0
	public static string LastSummonType; //Field offset: 0x8
	[Header("Unique")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text label; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x130
	[SerializeField]
	private List<SummonTypeTab> tabs; //Field offset: 0x138
	[SerializeField]
	[Space]
	private TMP_Text infoText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CanvasGroup backgroundState; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup shadowState; //Field offset: 0x150
	[SerializeField]
	private CanvasGroup summonUiCanvasGroup; //Field offset: 0x158
	[SerializeField]
	private CanvasGroup skipCanvasGroup; //Field offset: 0x160
	[SerializeField]
	private SummonOneCardResult summonOneCardResult; //Field offset: 0x168
	[SerializeField]
	private SummonTenCardsResult summonTenCardsResult; //Field offset: 0x170
	[SerializeField]
	private SummonGuaranteedCounterPanel summonGuaranteedCounterPanel; //Field offset: 0x178
	[SerializeField]
	private SummonSnapScroll summonSnapScroll; //Field offset: 0x180
	[SerializeField]
	private SummonButtonsPanel buttonsPanel; //Field offset: 0x188
	[SerializeField]
	[Space]
	private DownloadImage backImage; //Field offset: 0x190
	[SerializeField]
	private Material fxMaterial; //Field offset: 0x198
	[SerializeField]
	private GameObject fxParticle; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private GameObject findButtonState; //Field offset: 0x1A8
	[SerializeField]
	private DownloadImage findIcon; //Field offset: 0x1B0
	[SerializeField]
	[Space]
	private FeaturedContainer featuredContainer; //Field offset: 0x1B8
	[Header("Live Ops Fields")]
	[SerializeField]
	private SummonLiveOpsPanel summonLiveOpsPanel; //Field offset: 0x1C0
	[SerializeField]
	private SummonIncreasedChancesPanel summonIncreasedChancesPanel; //Field offset: 0x1C8
	[SerializeField]
	private SummonIncreasedChancesPanel summonIncreasedChancesFooterPanel; //Field offset: 0x1D0
	[Header("Fragment Summon Fields")]
	[SerializeField]
	private FragmentSummonPanel fragmentSummonPanel; //Field offset: 0x1D8
	[SerializeField]
	private SummonTypeTab fragmentSummonTab; //Field offset: 0x1E0
	[SerializeField]
	private GameObject fragmentLockedTabState; //Field offset: 0x1E8
	[SerializeField]
	private RectTransform fragmentTabRect; //Field offset: 0x1F0
	[Header("Live Ops Summon")]
	[SerializeField]
	private SummonTypeTab liveOpsSummonTab; //Field offset: 0x1F8
	[SerializeField]
	private TimerBarUI liveOpsSummonTimerBar; //Field offset: 0x200
	[SerializeField]
	private GameObject titleBackgroundState; //Field offset: 0x208
	[SerializeField]
	private GameObject specialTitleBackgroundState; //Field offset: 0x210
	[SerializeField]
	private DownloadImage specialTitleBackground; //Field offset: 0x218
	[SerializeField]
	private SummonTooltipPanel summonTooltipPanel; //Field offset: 0x220
	[SerializeField]
	private SummonTooltipPanel fragmentTooltipPanel; //Field offset: 0x228
	[SerializeField]
	private float summonUiFadeDuration; //Field offset: 0x230
	[SerializeField]
	private float skipFadeShowDuration; //Field offset: 0x234
	[SerializeField]
	private float skipFadeHideDuration; //Field offset: 0x238
	private IFeatureAlerts _featureAlerts; //Field offset: 0x240
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x248
	private IFeatureSummon _featureSummon; //Field offset: 0x250
	private IFeatureTutorial _featureTutorial; //Field offset: 0x258
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x260
	private IFeatureTimer _featureTimer; //Field offset: 0x268
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x270
	private IFeatureResources _featureResources; //Field offset: 0x278
	private IFeaturePlayer _featurePlayer; //Field offset: 0x280
	private IFeatureMail _featureMail; //Field offset: 0x288
	private IFeatureRank _featureRank; //Field offset: 0x290
	private IConfigLiveOpsEvent _liveOpsEvent; //Field offset: 0x298
	private IUI _ui; //Field offset: 0x2A0
	private Sprite _defaultBackSprite; //Field offset: 0x2A8
	private Tweener _backColorTwiner; //Field offset: 0x2B0
	private Tweener _fxColorTwiner; //Field offset: 0x2B8
	private readonly float _changeColorDuration; //Field offset: 0x2C0
	private Tween _skipAnimation; //Field offset: 0x2C8
	private Tween _showBackgroundTween; //Field offset: 0x2D0
	private int _tabIndex; //Field offset: 0x2D8
	private bool _is3DChip; //Field offset: 0x2DC
	private bool _canPurchaseChipsViaGems; //Field offset: 0x2DD
	private bool _isMultiplierSummonLiveOps; //Field offset: 0x2DE
	private bool _isGuaranteedCardLiveOps; //Field offset: 0x2DF
	private string _idMultiplier; //Field offset: 0x2E0
	private IRankLock _fragmentLock; //Field offset: 0x2E8
	private bool _isAdRewardStartedState; //Field offset: 0x2F0
	private string _liveOpsLocalizationKey; //Field offset: 0x2F8
	[Nullable(2)]
	private SummonCardsResultBase _currentSummonResult; //Field offset: 0x300
	private CancellationTokenSource _summonChip3dAnimationTokenSource; //Field offset: 0x308
	private Summon3dChipWidget _summon3dChipWidget; //Field offset: 0x310
	[Nullable(2)]
	private Coroutine _updateTabCoroutine; //Field offset: 0x318

	private string CurrentSummonType
	{
		private get { } //Length: 196
	}

	private bool IsFeaturedLiveOpsSummon
	{
		private get { } //Length: 68
	}

	private bool IsFragment
	{
		private get { } //Length: 16
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	private static SummonWindow() { }

	public SummonWindow() { }

	[CompilerGenerated]
	private bool <OnOpen>b__82_0(SummonTypeTab t) { }

	[CompilerGenerated]
	private void <OnSummonChip3dAsync>b__103_0() { }

	[CompilerGenerated]
	private void <OnSummonChip3dAsync>b__103_1() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private string get_CurrentSummonType() { }

	private bool get_IsFeaturedLiveOpsSummon() { }

	private bool get_IsFragment() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private IEnumerable<IDataSummonCard> GetLiveOpsSummonCard(string summonType) { }

	private void HideSkip() { }

	private void OnAdRewardsSummonShowed() { }

	public virtual void OnBack() { }

	private void OnBackResult() { }

	public virtual void OnCreate() { }

	public void OnFindButtonClick() { }

	public void OnFragmentLockedTap() { }

	private void OnFragmentSummon(IConfigCard cardConfig) { }

	public void OnInfoButtonClick() { }

	private void OnLiveOpsStatusChanged(string eventId) { }

	protected virtual void OnOpen() { }

	private void OnShowCardsResult() { }

	private void OnShowUIResult() { }

	public void OnSkipTap() { }

	private void OnSummon(IDataEventSummon eventData) { }

	[AsyncStateMachine(typeof(<OnSummonAsync>d__101))]
	private UniTask OnSummonAsync(IDataEventSummon eventData) { }

	[AsyncStateMachine(typeof(<OnSummonChip3dAsync>d__103))]
	private UniTask OnSummonChip3dAsync(IDataEventSummon eventData, CancellationToken token) { }

	private void OnSummonGateAsync(IDataEventSummon eventData) { }

	private void OnTabSelected(TabInfo tabInfo) { }

	public void OnTabTap(int index) { }

	public void OnTabTap(string summonType) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void SetTooltipPanel(bool isFragment) { }

	private void SetupFindButton(string chipCurrency) { }

	private bool SetupLiveOpsSummonTab(SummonTypeTab tab) { }

	private void SetupSummonResult(IReadOnlyList<ISummonItem> summonItems, bool isHideButton) { }

	private void ShowSkip() { }

	private void Summon3dChipWidgetHide(bool fast = false) { }

	private void Summon3dChipWidgetShow() { }

	private void TimerUpdatedHandler() { }

	private void UpdateAlerts(int index) { }

	private void UpdateBackColors(Color summonColor) { }

	private void UpdateButtons() { }

	[IteratorStateMachine(typeof(<UpdateFeaturedTabAfterSecond>d__96))]
	private IEnumerator UpdateFeaturedTabAfterSecond() { }

	private void UpdateInfoText() { }

	private void UpdateSummonGuaranteedCounterPanel() { }

	private void UpdateSummonPanels() { }

}

