namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaPanelLeague : ArenaPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigArenaLeague, Int32> <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigArenaLeague, Int32> <>9__18_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnOpen>b__13_0(IConfigArenaLeague l) { }

		[NullableContext(0)]
		internal int <PrepareDynamicControllers>b__18_0(IConfigArenaLeague l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public ArenaPanelLeague <>4__this; //Field offset: 0x10
		public int leagueIndex; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal void <ScrollTo>b__0() { }

	}

	[CompilerGenerated]
	private struct <ScrollTo>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaPanelLeague <>4__this; //Field offset: 0x18
		public int leagueIndex; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass14_0 <>8__1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private ArenaLeaguesDynamicGrid leaguesDynamicGrid; //Field offset: 0x30
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x38
	[SerializeField]
	private Transform progressTransform; //Field offset: 0x40
	[SerializeField]
	private Slider cupsProgress; //Field offset: 0x48
	[SerializeField]
	private Transform cupsTransform; //Field offset: 0x50
	[SerializeField]
	private ArenaCupsPointer cupsPointer; //Field offset: 0x58
	[SerializeField]
	private ScrollArrows scrollArrows; //Field offset: 0x60
	[SerializeField]
	private float scrollMoveTime; //Field offset: 0x68
	private readonly List<ArenaLeaguePointsMilestone> _milestones; //Field offset: 0x70
	private List<ArenaLeagueController> _dynamicGridControllers; //Field offset: 0x78
	[Nullable(2)]
	private Tween _scrollTween; //Field offset: 0x80
	private IFeatureArena _featureArena; //Field offset: 0x88

	public ArenaPanelLeague() { }

	public virtual void OnCreate() { }

	public virtual void OnOpen(ITabInfoPayload payload) { }

	public virtual void OnRefresh() { }

	private void PrepareDynamicControllers(IConfigPVP pvpConfig) { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__14))]
	private UniTask ScrollTo(int leagueIndex, CancellationToken token) { }

	private void SetupScrollArrows(int leagueIndex) { }

}

