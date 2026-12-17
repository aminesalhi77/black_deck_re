namespace BlackDeck.Features;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class FeatureTutorialStage : FeatureTutorialBase<IConfigTutorialStage>, IFeatureTutorialStage
{
	[CompilerGenerated]
	private struct <OnClickBackground>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTutorialStage <>4__this; //Field offset: 0x18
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
		public FeatureTutorialStage <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string itemId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigTutorialItem> <>7__wrap1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnStepComplete>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTutorialStage <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool skip; //Field offset: 0x28
		private TutorialPhase <phase>5__2; //Field offset: 0x2C
		private int <turn>5__3; //Field offset: 0x30
		private int <battleStage>5__4; //Field offset: 0x34
		private int <rank>5__5; //Field offset: 0x38
		private int <lastStage>5__6; //Field offset: 0x3C
		[Nullable(0)]
		private string <claimedMission>5__7; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataModelMission> <notClaimedMissions>5__8; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataModelMission> <notCompleteMissions>5__9; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDeckCard> <cards>5__10; //Field offset: 0x58
		[Nullable(0)]
		private FeatureTutorialStep <step>5__11; //Field offset: 0x60
		private bool <forceComplete>5__12; //Field offset: 0x68
		[Nullable(0)]
		private FeatureTutorialStep <completeStep>5__13; //Field offset: 0x70
		private Awaiter <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PauseBattle>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public float secondsDelay; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public FeatureTutorialStage <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StageTrigger>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTutorialStage <>4__this; //Field offset: 0x18
		public TutorialPlace place; //Field offset: 0x20
		public TutorialPhase phase; //Field offset: 0x24
		public CancellationToken token; //Field offset: 0x28
		public bool isFirst; //Field offset: 0x30
		public int turn; //Field offset: 0x34
		public int battleStage; //Field offset: 0x38
		public int rank; //Field offset: 0x3C
		public int lastStage; //Field offset: 0x40
		[Nullable(0)]
		public string claimedMission; //Field offset: 0x48
		public bool isBanned; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> notClaimedMissions; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> notCompleteMissions; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDeckCard> playerCards; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		[Nullable(0)]
		private FeatureTutorialStep <step>5__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<IFeatureTutorialStep> OnStepStart; //Field offset: 0x0
	private const float TIMESCALE_PAUSE = 0; //Field offset: 0x0
	private readonly List<FeatureTutorialStep> _steps; //Field offset: 0x68
	private FeatureTutorialStep _stepActive; //Field offset: 0x70
	private FeatureTutorialStep _stepWait; //Field offset: 0x78
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x80
	private IFeatureMissions _featureMissions; //Field offset: 0x88
	private IFeaturePlayer _featurePlayer; //Field offset: 0x90
	private IFeatureTutorialCustom _featureTutorialCustom; //Field offset: 0x98
	private float _timescalePrevious; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <IsStarted>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0xA8

	public static event Action<IFeatureTutorialStep> OnStepStart
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public bool IsMain
	{
		 get { } //Length: 176
	}

	public private override bool IsStarted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IFeatureTutorialStep StepActive
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<FeatureTutorialStep> Steps
	{
		 get { } //Length: 8
	}

	public FeatureTutorialStage(IConfigTutorialStage stageConfig, bool isComplete) { }

	[CompilerGenerated]
	public static void add_OnStepStart(Action<IFeatureTutorialStep> value) { }

	public virtual void Began() { }

	public virtual void Cancel() { }

	public virtual bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards) { }

	public virtual void Complete() { }

	public void CurrentStepComplete() { }

	private bool FirstStepCanRun(FeatureTutorialStep step, TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards) { }

	public bool get_IsMain() { }

	[CompilerGenerated]
	public override bool get_IsStarted() { }

	[CompilerGenerated]
	public string get_Name() { }

	public override IFeatureTutorialStep get_StepActive() { }

	public IReadOnlyList<FeatureTutorialStep> get_Steps() { }

	private List<TutorialItem> GetItems() { }

	[AsyncStateMachine(typeof(<OnClickBackground>d__35))]
	public UniTask OnClickBackground(CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnClickItem>d__36))]
	public UniTask OnClickItem(string itemId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnStepComplete>d__39))]
	private UniTask OnStepComplete(bool skip, CancellationToken token) { }

	[AsyncStateMachine(typeof(<PauseBattle>d__33))]
	private UniTask PauseBattle(float secondsDelay, CancellationToken token) { }

	[CompilerGenerated]
	public static void remove_OnStepStart(Action<IFeatureTutorialStep> value) { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_IsStarted(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[AsyncStateMachine(typeof(<StageTrigger>d__32))]
	public UniTask StageTrigger(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards, bool isFirst, CancellationToken token) { }

	public virtual string ToString() { }

}

