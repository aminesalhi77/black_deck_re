namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaLeagueRewardElement : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__13_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ClaimReward>b__13_1() { }

	}

	[CompilerGenerated]
	private struct <ClaimReward>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaLeagueRewardElement <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<LeagueReward> <>u__1; //Field offset: 0x20
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage rewardIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x38
	[SerializeField]
	private GameObject activeState; //Field offset: 0x40
	[SerializeField]
	private GameObject activeStateAndTop100; //Field offset: 0x48
	[SerializeField]
	private GameObject nameState; //Field offset: 0x50
	[SerializeField]
	private GameObject readyState; //Field offset: 0x58
	[SerializeField]
	private GameObject top100InactiveState; //Field offset: 0x60
	private IFeatureArena _featureArena; //Field offset: 0x68
	private IFeatureMail _featureMail; //Field offset: 0x70
	private Leagues _leagueId; //Field offset: 0x78
	private bool _isClaiming; //Field offset: 0x7C

	public ArenaLeagueRewardElement() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <ClaimReward>b__13_0(IConfigArenaLeague l) { }

	[CompilerGenerated]
	private bool <ClaimReward>b__13_2() { }

	[AsyncStateMachine(typeof(<ClaimReward>d__13))]
	private UniTaskVoid ClaimReward(CancellationToken token) { }

	public void OnRewardButtonClick() { }

	public virtual void ResetElement() { }

	internal void Setup(IConfigArenaLeague leagueCfg) { }

}

