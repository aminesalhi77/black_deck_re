namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureTutorial : FeatureBase, IFeatureTutorial, IFeature, IFeatureLateUpdate
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FeatureTutorialStage, Boolean> <>9__20_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<FeatureTutorialStage, Boolean> <>9__22_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<FeatureTutorialStage, Boolean> <>9__22_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_IsComplete>b__20_0(FeatureTutorialStage stage) { }

		[NullableContext(0)]
		internal bool <get_IsCompleteMain>b__22_0(FeatureTutorialStage stage) { }

		[NullableContext(0)]
		internal bool <get_IsCompleteMain>b__22_1(FeatureTutorialStage stage) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public string stageName; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <IsCompleteStage>b__0(FeatureTutorialStage stage) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public TutorialPlace place; //Field offset: 0x10
		public TutorialPhase phase; //Field offset: 0x14
		public int turn; //Field offset: 0x18
		public int battleStage; //Field offset: 0x1C
		public int rank; //Field offset: 0x20
		public int lastStage; //Field offset: 0x24
		[Nullable(0)]
		public string claimedMission; //Field offset: 0x28
		public bool isBanned; //Field offset: 0x30
		[Nullable(0)]
		public FeatureTutorial <>4__this; //Field offset: 0x38

		public <>c__DisplayClass30_0() { }

		[NullableContext(0)]
		internal bool <GetStageThatCanRun>b__0(FeatureTutorialStage stage) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public TutorialPlace place; //Field offset: 0x10
		public TutorialPhase phase; //Field offset: 0x14
		public int turn; //Field offset: 0x18
		public int battleStage; //Field offset: 0x1C
		public int rank; //Field offset: 0x20
		public int lastStage; //Field offset: 0x24
		[Nullable(0)]
		public string claimedMission; //Field offset: 0x28
		public bool isBanned; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> notClaimedMissions; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> notCompleteMissions; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDeckCard> playerCards; //Field offset: 0x48
		[Nullable(0)]
		public Func<FeatureTutorialStage, Boolean> <>9__0; //Field offset: 0x50

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <StageTrigger>b__0(FeatureTutorialStage stage) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public string stageId; //Field offset: 0x10

		public <>c__DisplayClass37_0() { }

		internal bool <CheatSkipTutorial>b__0(FeatureTutorialStage s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_1
	{
		[Nullable(0)]
		public string stageId; //Field offset: 0x10

		public <>c__DisplayClass37_1() { }

		internal bool <CheatSkipTutorial>b__1(FeatureTutorialStage s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public IFeatureTutorialStage stageActive; //Field offset: 0x10

		public <>c__DisplayClass43_0() { }

		internal bool <OnRoleChanged>b__0(FeatureTutorialStage s) { }

	}

	[CompilerGenerated]
	private struct <CheatSkipTutorial>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IConfigTutorialStage beforeThis; //Field offset: 0x18
		public bool isOnlyMain; //Field offset: 0x20
		[Nullable(0)]
		public FeatureTutorial <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestTutorialCheatComplete> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnClickBackground>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTutorial <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnClickItem>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTutorial <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string id; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private readonly List<FeatureTutorialStage> _stages; //Field offset: 0x10
	private FeatureTutorialStage _activeStage; //Field offset: 0x18
	private IFeatureApplication _featureApplication; //Field offset: 0x20
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x28
	private IFeatureMissions _featureMissions; //Field offset: 0x30
	private IFeaturePlayer _featurePlayer; //Field offset: 0x38
	private IFeatureGuilds _featureGuilds; //Field offset: 0x40
	[CompilerGenerated]
	private Action<IFeatureTutorialStage> OnStageStart; //Field offset: 0x48
	[CompilerGenerated]
	private Action<IFeatureTutorialStep> OnStepStart; //Field offset: 0x50
	[CompilerGenerated]
	private Action<IFeatureTutorialStage> OnStageComplete; //Field offset: 0x58

	public override event Action<IFeatureTutorialStage> OnStageComplete
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IFeatureTutorialStage> OnStageStart
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IFeatureTutorialStep> OnStepStart
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override bool IsComplete
	{
		 get { } //Length: 252
	}

	public override bool IsCompleteFirstStage
	{
		 get { } //Length: 108
	}

	public override bool IsCompleteMain
	{
		 get { } //Length: 432
	}

	public override bool IsCompleteSecondStage
	{
		 get { } //Length: 108
	}

	public override OverrideCardItemId OverrideCardItemId
	{
		 get { } //Length: 296
	}

	private static FeatureTutorial() { }

	public FeatureTutorial() { }

	[CompilerGenerated]
	public override void add_OnStageComplete(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public override void add_OnStageStart(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public override void add_OnStepStart(Action<IFeatureTutorialStep> value) { }

	[AsyncStateMachine(typeof(<CheatSkipTutorial>d__37))]
	public UniTask CheatSkipTutorial(IConfigTutorialStage beforeThis, bool isOnlyMain, CancellationToken token) { }

	public override bool get_IsComplete() { }

	public override bool get_IsCompleteFirstStage() { }

	public override bool get_IsCompleteMain() { }

	public override bool get_IsCompleteSecondStage() { }

	public override OverrideCardItemId get_OverrideCardItemId() { }

	public override IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null) { }

	public override void Initialize(IReadOnlyList<IConfigTutorialStage> stages) { }

	public override bool IsCompleteStage(string stageName) { }

	public override bool IsNeedReturnToMainMenu() { }

	[AsyncStateMachine(typeof(<OnClickBackground>d__35))]
	public override UniTask OnClickBackground(CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnClickItem>d__36))]
	public override UniTask OnClickItem(string id, CancellationToken token) { }

	public virtual void OnDispose() { }

	private void OnGuildLeave() { }

	public override void OnLateUpdate() { }

	private void OnRoleChanged(bool isPromoted) { }

	[CompilerGenerated]
	public override void remove_OnStageComplete(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public override void remove_OnStageStart(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public override void remove_OnStepStart(Action<IFeatureTutorialStep> value) { }

	public override void SetCompleteStage(string stageId) { }

	[NullableContext(2)]
	public override IFeatureTutorialStage StageActive() { }

	public override void StageCancel() { }

	public override void StageComplete() { }

	public override IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null) { }

	private void StepStart(IFeatureTutorialStep step) { }

}

