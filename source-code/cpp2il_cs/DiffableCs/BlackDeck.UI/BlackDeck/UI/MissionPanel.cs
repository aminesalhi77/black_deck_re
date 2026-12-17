namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MissionPanel : ScaleElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelMission, Boolean> <>9__51_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__65_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__65_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__65_5; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__65_7; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <Setup>b__51_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <UpdateProgress>b__65_1(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <UpdateProgress>b__65_3(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <UpdateProgress>b__65_5(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <UpdateProgress>b__65_7(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		[Nullable(0)]
		public MissionPanel <>4__this; //Field offset: 0x10
		public int tier; //Field offset: 0x18

		public <>c__DisplayClass64_0() { }

		internal bool <CheckLockForMainMission>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public MissionType missionType; //Field offset: 0x10
		[Nullable(0)]
		public MissionPanel <>4__this; //Field offset: 0x18

		public <>c__DisplayClass65_0() { }

		internal bool <UpdateProgress>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_1
	{
		public MissionType missionType; //Field offset: 0x10
		public int tier; //Field offset: 0x14
		[Nullable(0)]
		public MissionPanel <>4__this; //Field offset: 0x18

		public <>c__DisplayClass65_1() { }

		internal bool <UpdateProgress>b__2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_2
	{
		public MissionType missionType; //Field offset: 0x10
		public int tier; //Field offset: 0x14

		public <>c__DisplayClass65_2() { }

		internal bool <UpdateProgress>b__6(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private struct <CheatCompleteProcess>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MissionPanel <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimProcess>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MissionPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isRewardFromAd; //Field offset: 0x28
		public int coinsFactor; //Field offset: 0x2C
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private enum ButtonType
	{
		Go = 0,
		Claim = 1,
		Locked = 2,
		Complete = 3,
	}

	[SerializeField]
	protected GameObject activeBorder; //Field offset: 0x68
	[SerializeField]
	protected GameObject iconPanel; //Field offset: 0x70
	[SerializeField]
	protected DownloadImage iconImage; //Field offset: 0x78
	[SerializeField]
	protected Image iconBackImage; //Field offset: 0x80
	[SerializeField]
	protected Image iconBackGoldImage; //Field offset: 0x88
	[SerializeField]
	protected TMP_Text descriptionLabel; //Field offset: 0x90
	[SerializeField]
	[Space]
	protected GameObject tierPanel; //Field offset: 0x98
	[SerializeField]
	protected TMP_Text tierText; //Field offset: 0xA0
	[SerializeField]
	[Space]
	protected Image nextArrow; //Field offset: 0xA8
	[SerializeField]
	protected Image nextArrowActive; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private MissionTimerUI timer; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private GameObject partPanel; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text partText; //Field offset: 0xC8
	[SerializeField]
	[Space]
	protected RectTransform rewardContainer; //Field offset: 0xD0
	[SerializeField]
	[Space]
	protected Slider progressSlider; //Field offset: 0xD8
	[SerializeField]
	protected TMP_Text progressLabel; //Field offset: 0xE0
	[SerializeField]
	[Space]
	protected GameObject lockedState; //Field offset: 0xE8
	[SerializeField]
	protected GameObject lockedByRankState; //Field offset: 0xF0
	[SerializeField]
	protected GameObject completeState; //Field offset: 0xF8
	[SerializeField]
	protected GameObject goState; //Field offset: 0x100
	[SerializeField]
	protected GameObject claimState; //Field offset: 0x108
	[SerializeField]
	protected GameObject claimWithAdsState; //Field offset: 0x110
	[SerializeField]
	protected RectTransform claimWithAdsBtn; //Field offset: 0x118
	[SerializeField]
	protected GameObject cheatCompleteButton; //Field offset: 0x120
	[SerializeField]
	protected GameObject adRewardLabel; //Field offset: 0x128
	[SerializeField]
	protected GameObject adSkipTicketLabel; //Field offset: 0x130
	[SerializeField]
	[Space]
	protected LayoutGroup contentPanel; //Field offset: 0x138
	[SerializeField]
	protected LayoutElement contentLayout; //Field offset: 0x140
	[SerializeField]
	[Space]
	protected GameObject fading; //Field offset: 0x148
	[SerializeField]
	protected TMP_Text lockByRankText; //Field offset: 0x150
	[SerializeField]
	[Space]
	protected float normalHeight; //Field offset: 0x158
	[SerializeField]
	protected float noIconHeight; //Field offset: 0x15C
	[SerializeField]
	protected float noIconNoRewardHeight; //Field offset: 0x160
	private IDataModelMission _missionData; //Field offset: 0x168
	private int _missionIndex; //Field offset: 0x170
	private readonly List<MissionRewardItem> _rewards; //Field offset: 0x178
	private float _contentPreferredHeight; //Field offset: 0x180
	private bool _isCompleteAndCollectedState; //Field offset: 0x184
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x188
	private IFeatureTransitionTooltips _featureTransitionTooltips; //Field offset: 0x190
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x198
	private IFeatureMissions _featureMissions; //Field offset: 0x1A0
	private IFeaturePlayer _featurePlayer; //Field offset: 0x1A8
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1B0
	private bool _isShowAd; //Field offset: 0x1B8
	private UniTask _claimReward; //Field offset: 0x1C0

	public IDataModelMission GetMissionData
	{
		 get { } //Length: 8
	}

	public bool IsCompleteAndCollectedState
	{
		 get { } //Length: 8
	}

	public MissionPanel() { }

	[CompilerGenerated]
	private void <ClaimProcess>b__61_0() { }

	[CompilerGenerated]
	private bool <UpdateProgress>b__65_4(IDataModelMission m) { }

	public void CheatCompleteButtonClick() { }

	[AsyncStateMachine(typeof(<CheatCompleteProcess>d__62))]
	private UniTaskVoid CheatCompleteProcess(CancellationToken token) { }

	private ButtonType CheckLockForMainMission(ButtonType buttonType) { }

	public void ClaimButtonClick() { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__61))]
	private UniTask ClaimProcess(CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1) { }

	public void ClaimWithAdsClick() { }

	private void ClearRewards() { }

	public IDataModelMission get_GetMissionData() { }

	public bool get_IsCompleteAndCollectedState() { }

	public void GoButtonClick() { }

	public void LockedButtonClick() { }

	private void OnAdRewardAfterShowed(bool isShowed) { }

	private void OnAdRewardShowed() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelMission missionData, int index = -1, IDataModelMission prevMissionData = null) { }

	private void UpdateButtons() { }

	private int UpdateProgress() { }

	private void UpdateRewards() { }

}

