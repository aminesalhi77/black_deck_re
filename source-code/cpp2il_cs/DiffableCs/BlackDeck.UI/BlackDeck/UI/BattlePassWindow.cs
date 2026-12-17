namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class BattlePassWindow : BaseWindowWithData<BattlePassWindowData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass75_0
	{
		public int scrollTargetIndex; //Field offset: 0x10

		public <>c__DisplayClass75_0() { }

		[NullableContext(0)]
		internal bool <SetupScroll>b__0(DynamicElement<BattlePassLevelElement, BattlePassDynamicGridController> t) { }

	}

	[CompilerGenerated]
	private struct <ScrollTo>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public BattlePassWindow <>4__this; //Field offset: 0x20
		public int scrollIndex; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateLeaderboard>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattlePassWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private enum Tab
	{
		Season = 0,
		Tournament = 1,
	}

	private const string adRewardFormat = "+{0} <sprite name=BattlePassExp>"; //Field offset: 0x0
	[Header("Common")]
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x120
	[SerializeField]
	private GameObject findButtonState; //Field offset: 0x128
	[SerializeField]
	private GameObject activeState; //Field offset: 0x130
	[SerializeField]
	private GameObject finishedState; //Field offset: 0x138
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x140
	[SerializeField]
	private DownloadImage seasonImage; //Field offset: 0x148
	[SerializeField]
	private TMP_Text seasonNameText; //Field offset: 0x150
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x158
	[SerializeField]
	private Slider progressSlider; //Field offset: 0x160
	[SerializeField]
	private TMP_Text progressText; //Field offset: 0x168
	[SerializeField]
	private TMP_Text nextLevelText; //Field offset: 0x170
	[Header("Ad button")]
	[SerializeField]
	private AdButtonView adView; //Field offset: 0x178
	[SerializeField]
	private GameObject adButton; //Field offset: 0x180
	[SerializeField]
	private TMP_Text adText; //Field offset: 0x188
	[Header("Season")]
	[SerializeField]
	[Space]
	private RectTransform contentRect; //Field offset: 0x190
	[SerializeField]
	private BattlePassDynamicGrid battlePassGrid; //Field offset: 0x198
	[SerializeField]
	private int bottomScrollPadding; //Field offset: 0x1A0
	[SerializeField]
	private float scrollMoveTime; //Field offset: 0x1A4
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x1A8
	[SerializeField]
	private RectTransform gridView; //Field offset: 0x1B0
	[SerializeField]
	private GameObject seasonButtonsState; //Field offset: 0x1B8
	[SerializeField]
	private GameObject claimAllButton; //Field offset: 0x1C0
	[SerializeField]
	private GameObject rewardsPanelState; //Field offset: 0x1C8
	[SerializeField]
	private LootItem freeReward; //Field offset: 0x1D0
	[SerializeField]
	private LootItem premiumReward; //Field offset: 0x1D8
	[SerializeField]
	private TMP_Text levelReward; //Field offset: 0x1E0
	[Header("Get Pass buttons")]
	[SerializeField]
	private GameObject getDefaultState; //Field offset: 0x1E8
	[SerializeField]
	private GameObject getPremiumState; //Field offset: 0x1F0
	[SerializeField]
	private DefaultButton getDefaultButton; //Field offset: 0x1F8
	[SerializeField]
	private DefaultButton getPremiumButton; //Field offset: 0x200
	[SerializeField]
	private DefaultButton defaultButton; //Field offset: 0x208
	[SerializeField]
	private DefaultButton premiumButton; //Field offset: 0x210
	[Header("Shadow")]
	[SerializeField]
	[Space]
	private Canvas buttonsCanvas; //Field offset: 0x218
	[SerializeField]
	private Canvas shadowCanvas; //Field offset: 0x220
	[Header("Tournament")]
	[SerializeField]
	[Space]
	private GameObject leaderboardRewardsState; //Field offset: 0x228
	[SerializeField]
	private GameObject leaderboardState; //Field offset: 0x230
	[SerializeField]
	private LiveOpsLeaderboardPanel leaderboardPanel; //Field offset: 0x238
	[SerializeField]
	private LiveOpsLeaderboardRewards leaderboardRewards; //Field offset: 0x240
	private IFeatureMissions _featureMissions; //Field offset: 0x248
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x250
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x258
	private IFeatureTimer _featureTimer; //Field offset: 0x260
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x268
	private IConfigLiveOpsEvent _seasonConfig; //Field offset: 0x270
	private IConfigLiveOpsEvent _tournamentConfig; //Field offset: 0x278
	private IDataModelLiveOps _eventData; //Field offset: 0x280
	private readonly List<BattlePassDynamicGridController> _dynamicGridControllers; //Field offset: 0x288
	private DynamicElement<BattlePassLevelElement, BattlePassDynamicGridController> _rewardPanelElement; //Field offset: 0x290
	private UniTask _scrollTask; //Field offset: 0x298
	[Nullable(0)]
	private UniTask<Boolean> _adsTask; //Field offset: 0x2A8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattlePassWindow() { }

	[CompilerGenerated]
	private void <OnClickClaimAll>b__82_0() { }

	[CompilerGenerated]
	private void <ScrollTo>b__76_0() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetupSeasonRewards>b__67_0(DynamicElement<BattlePassLevelElement, BattlePassDynamicGridController> t) { }

	public virtual WindowType get_WindowType() { }

	private Tab GetTab() { }

	private bool IsClaimAllActive() { }

	public void OnAdButtonClick() { }

	public void OnClickClaimAll() { }

	public void OnClickDefaultPassButton() { }

	public void OnClickFindButton() { }

	public void OnClickInfoButton() { }

	public void OnClickPremiumPassButton() { }

	public void OnClickTab(int index) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	private void OnMissionsChanged() { }

	private void OnNeedRefresh(IEventBase eventBase) { }

	private void OnNeedRefresh(string id) { }

	protected virtual void OnOpen() { }

	public void OnRewardPanelClick() { }

	public void OnScrollChanged(Vector2 change) { }

	private void OnSeasonFinished(string id) { }

	private void OnTimerUpdated() { }

	private void Refresh() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__76))]
	private UniTask ScrollTo(int scrollIndex, CancellationToken token) { }

	public virtual void SetOrderCanvases(int order) { }

	private void SetupBottomPanel() { }

	private void SetupProgressBar() { }

	private void SetupScroll() { }

	private void SetupSeasonPanel() { }

	private void SetupSeasonRewards() { }

	private void SetupTournamentPanel(bool isRefreshing) { }

	private void SetupTournamentRules() { }

	private void SetupWindow() { }

	private void TransitionShowInfoPopUp() { }

	[AsyncStateMachine(typeof(<UpdateLeaderboard>d__65))]
	private UniTask UpdateLeaderboard(CancellationToken token) { }

	private void UpdateRewardPanelState() { }

}

