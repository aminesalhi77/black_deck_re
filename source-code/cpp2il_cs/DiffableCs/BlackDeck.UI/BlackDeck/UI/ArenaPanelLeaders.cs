namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaPanelLeaders : ArenaPanel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <UpdateArenaPlayer>b__0(IDataModelArenaPlayer p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public ArenaPanelLeaders <>4__this; //Field offset: 0x10
		public int position; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal ArenaEnemyLeaderController <OnRefresh>b__0(IDataModelArenaPlayer l) { }

	}

	[CompilerGenerated]
	private struct <UpdateLeaderboardAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaPanelLeaders <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private ArenaEnemyLeaderDynamicGrid leaderDynamicGrid; //Field offset: 0x30
	private IFeatureArena _featureArena; //Field offset: 0x38
	private IFeatureGuilds _featureGuilds; //Field offset: 0x40
	private IReadOnlyList<IDataModelArenaPlayer> _leaderboards; //Field offset: 0x48

	public ArenaPanelLeaders() { }

	public virtual void OnCreate() { }

	public virtual void OnOpen(ITabInfoPayload payload) { }

	public virtual void OnRefresh() { }

	public virtual void ResetElement() { }

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer) { }

	private void UpdateLeaderboard() { }

	[AsyncStateMachine(typeof(<UpdateLeaderboardAsync>d__7))]
	private UniTask UpdateLeaderboardAsync(CancellationToken token) { }

}

