namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TrophyRoadWindow : BaseWindowWithData<TrophyRoadWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		[Nullable(0)]
		public IDataModelMission mission; //Field offset: 0x10

		public <>c__DisplayClass67_0() { }

		internal bool <SetupScrollSpecialMission>b__0(DynamicElement<TrophyRoadLevelPanel, TrophyRoadDynamicGridController> e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		[Nullable(0)]
		public IDataModelMission nextRewardMission; //Field offset: 0x10

		public <>c__DisplayClass70_0() { }

		internal bool <SetupScrollNextMission>b__0(DynamicElement<TrophyRoadLevelPanel, TrophyRoadDynamicGridController> e) { }

	}

	[CompilerGenerated]
	private struct <ScrollOnOpen>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TrophyRoadWindow <>4__this; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ScrollTo>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public TrophyRoadWindow <>4__this; //Field offset: 0x20
		public int scrollIndex; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string descriptionLocalizationKey = "Windows.Event.{0}.Description"; //Field offset: 0x0
	private const string subTitleLocalizationKey = "Windows.Event.{0}.SubTitle"; //Field offset: 0x0
	private const string titleLocalizationKey = "Windows.Event.{0}.Title"; //Field offset: 0x0
	private const string infoLocalizationKey = "Windows.Event.{0}.Info"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private DownloadImage tropyRoadImage; //Field offset: 0x128
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x130
	[SerializeField]
	private TrophyRoadLevelBar levelProgressBar; //Field offset: 0x138
	[SerializeField]
	private TrophyRoadEventBar eventProgressBar; //Field offset: 0x140
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text subTitleText; //Field offset: 0x150
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x160
	[SerializeField]
	[Space]
	private float scrollMoveTime; //Field offset: 0x168
	[SerializeField]
	private RectTransform contentRect; //Field offset: 0x170
	[SerializeField]
	private RectTransform gridView; //Field offset: 0x178
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x180
	[SerializeField]
	private TrophyRoadDynamicGrid dynamicGrid; //Field offset: 0x188
	[SerializeField]
	private GameObject topArrowState; //Field offset: 0x190
	[SerializeField]
	private GameObject bottomArrowState; //Field offset: 0x198
	[SerializeField]
	[Space]
	private GameObject specialPanelState; //Field offset: 0x1A0
	[SerializeField]
	private GameItem specialPanelItem; //Field offset: 0x1A8
	[SerializeField]
	private TrophyRoadLevelItem specialPanelLevelItem; //Field offset: 0x1B0
	[SerializeField]
	[Space]
	private DownloadImage bonusRewardImage; //Field offset: 0x1B8
	[SerializeField]
	private GameObject bonusPanelClaimState; //Field offset: 0x1C0
	[SerializeField]
	private GameObject bonusPanelInfoState; //Field offset: 0x1C8
	[SerializeField]
	private GameObject notificationState; //Field offset: 0x1D0
	[SerializeField]
	private TMP_Text notificationText; //Field offset: 0x1D8
	[SerializeField]
	[Space]
	private List<TrophyRoadColorElement> colorElements; //Field offset: 0x1E0
	[SerializeField]
	private List<ParticleSystem> colorParticles; //Field offset: 0x1E8
	[SerializeField]
	private List<ParticleSystem> extraColorParticles; //Field offset: 0x1F0
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x1F8
	[SerializeField]
	[Space]
	private GameObject lightUncompletedState; //Field offset: 0x200
	[SerializeField]
	private GameObject lightCompletedState; //Field offset: 0x208
	[SerializeField]
	[Space]
	private DefaultButton shopDefaultButton; //Field offset: 0x210
	[SerializeField]
	private ShopButton shopButton; //Field offset: 0x218
	[SerializeField]
	private DefaultButton infoButton; //Field offset: 0x220
	[SerializeField]
	private DownloadImage findButtonImage; //Field offset: 0x228
	private readonly List<TrophyRoadDynamicGridController> _dynamicGridControllers; //Field offset: 0x230
	private int _specialRewardScrollIndex; //Field offset: 0x238
	private int _nextRewardScrollIndex; //Field offset: 0x23C
	private float _nextRewardYPos; //Field offset: 0x240
	private float _nextSpecialRewardYPos; //Field offset: 0x244
	private float _prevSpecialRewardYPos; //Field offset: 0x248
	private UniTask _claimBonusRewardTask; //Field offset: 0x250
	private UniTask _scrollTask; //Field offset: 0x260
	private ILocalization _localization; //Field offset: 0x270
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0x278
	private IFeatureTimer _featureTimer; //Field offset: 0x280
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x288

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TrophyRoadWindow() { }

	[CompilerGenerated]
	private void <OnBonusRewardClicked>b__54_0() { }

	[CompilerGenerated]
	private void <ScrollTo>b__71_0() { }

	[CompilerGenerated]
	internal static void <SetupEventGraphic>g__SetupParticle|65_0(ParticleSystem particleSystem, Color color) { }

	private Vector3 CalculateScrollPosition(int scrollIndex) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void InvokeInfoButtonClicked() { }

	private void InvokeShopButtonClicked() { }

	public void OnBonusRewardClicked() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnFindButtonClicked() { }

	private void OnLiveOpsStatusChanged(string eventId) { }

	protected virtual void OnOpen() { }

	private void OnScoreChanged(string eventId) { }

	public void OnScrollArrowClicked() { }

	public void OnScrollChanged(Vector2 change) { }

	public void OnSpecialPanelClicked() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollOnOpen>d__74))]
	private UniTaskVoid ScrollOnOpen() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__71))]
	private UniTask ScrollTo(int scrollIndex, CancellationToken token) { }

	private void SetLightState(float progressValue) { }

	private void SetupEventGraphic(IConfigLiveOpsEvent config) { }

	private void SetupScroll() { }

	private void SetupScrollMissions(IReadOnlyList<IDataModelMission> missions) { }

	private void SetupScrollNextMission(IDataModelMission nextRewardMission) { }

	private void SetupScrollSpecialMission(List<IDataModelMission> specialRewardMissions) { }

	private void SetupSpecialRewardPanel(IDataModelMission rewardMission) { }

	private void UpdateBonusRewardPanel(int bonusRewardsCount) { }

	private void UpdateScroll(bool isForced) { }

}

