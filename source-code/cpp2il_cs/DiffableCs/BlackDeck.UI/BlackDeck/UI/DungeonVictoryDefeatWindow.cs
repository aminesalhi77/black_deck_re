namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DungeonVictoryDefeatWindow : StageVictoryDefeatWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal void <GoPreBattle>b__1() { }

		internal bool <GoPreBattle>b__2() { }

	}

	[CompilerGenerated]
	private struct <GoPreBattle>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public DungeonVictoryDefeatWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitPreBattle>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DungeonVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private SubscribeButton subscribeButton; //Field offset: 0x230
	[SerializeField]
	private XPBoostMapButton xpBoostButton; //Field offset: 0x238

	public DungeonVictoryDefeatWindow() { }

	[CompilerGenerated]
	private void <GoPreBattle>g__Action|7_0() { }

	[CompilerGenerated]
	private void <OnOpen>b__2_0() { }

	[CompilerGenerated]
	private void <OnOpen>b__2_1() { }

	[CompilerGenerated]
	private bool <WaitPreBattle>b__8_0() { }

	protected virtual void AfterOpen() { }

	[AsyncStateMachine(typeof(<GoPreBattle>d__7))]
	private UniTaskVoid GoPreBattle(CancellationToken token) { }

	public virtual void OnBack() { }

	protected virtual void OnContinueButtonClick() { }

	protected virtual void OnOpen() { }

	protected virtual void OnRepeatButtonClick() { }

	protected virtual void ResetWindow() { }

	protected virtual void SetupAdReward(bool isChangeState) { }

	protected virtual void SetupButtons() { }

	[AsyncStateMachine(typeof(<WaitPreBattle>d__8))]
	private UniTaskVoid WaitPreBattle(CancellationToken token) { }

}

