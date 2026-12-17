namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossResultsWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public GuildBossResultsWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <OnContinueTapAsync>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		internal void <OnContinueTapAsync>b__1() { }

		internal bool <OnContinueTapAsync>b__2() { }

	}

	[CompilerGenerated]
	private struct <OnContinueTapAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossResultsWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass11_0 <>8__1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitHide>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossResultsWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x1F0
	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty; //Field offset: 0x1F8
	[SerializeField]
	private GuildBossPanel bossPanel; //Field offset: 0x200
	[SerializeField]
	private GuildBossProgressPanel progressPanel; //Field offset: 0x208
	[SerializeField]
	private CardUIUpgradeAfterBattleContainer cardUIUpgradeAfterBattleContainer; //Field offset: 0x210
	[SerializeField]
	private XPBoostMapButton xpBoostButton; //Field offset: 0x218
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0x220
	[SerializeField]
	private GameObject killedState; //Field offset: 0x228

	public GuildBossResultsWindow() { }

	[CompilerGenerated]
	private bool <WaitHide>b__12_0() { }

	public void OnContinueTap() { }

	[AsyncStateMachine(typeof(<OnContinueTapAsync>d__11))]
	private UniTask OnContinueTapAsync(CancellationToken token) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<WaitHide>d__12))]
	private UniTask WaitHide(CancellationToken token) { }

}

