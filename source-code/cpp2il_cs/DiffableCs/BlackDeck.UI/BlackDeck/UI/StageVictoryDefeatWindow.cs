namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class StageVictoryDefeatWindow : VictoryDefeatWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <OnBackButtonClick>b__1() { }

		internal bool <OnBackButtonClick>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public bool waitBattle; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <StartBattle>b__1() { }

		internal IBaseWindow <StartBattle>g__OnShow|0() { }

	}

	[CompilerGenerated]
	private struct <ButtonsDelay>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isAdReward; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ContinueButtonDelay>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBackButtonClick>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public StageVictoryDefeatWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public StageVictoryDefeatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitBack>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Additional fields")]
	[SerializeField]
	protected CardUIUpgradeAfterBattleContainer cardUIUpgradeAfterBattleContainer; //Field offset: 0x1F0
	[SerializeField]
	[Space]
	protected GameObject continueButton; //Field offset: 0x1F8
	[SerializeField]
	protected GameObject continueDisabledButton; //Field offset: 0x200
	[SerializeField]
	protected GameObject backButton; //Field offset: 0x208
	[SerializeField]
	protected GameObject replayButton; //Field offset: 0x210
	[SerializeField]
	protected GameObject additionalButtons; //Field offset: 0x218
	protected VictoryDefeatWindowData _windowData; //Field offset: 0x220
	protected bool _isBackButtonDisabled; //Field offset: 0x228
	protected bool _isReplayButtonDisabled; //Field offset: 0x229

	protected StageVictoryDefeatWindow() { }

	[CompilerGenerated]
	private void <OnBackButtonClick>g__Action|11_0() { }

	[CompilerGenerated]
	private void <OnOpen>b__9_0() { }

	[CompilerGenerated]
	private void <ResetWindow>b__17_0() { }

	[CompilerGenerated]
	private bool <WaitBack>b__12_0() { }

	protected virtual void AnimationStage7() { }

	[AsyncStateMachine(typeof(<ButtonsDelay>d__21))]
	protected UniTask ButtonsDelay(bool isAdReward, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ContinueButtonDelay>d__20))]
	protected UniTask ContinueButtonDelay(CancellationToken token) { }

	protected void EnableButtons(bool isAdReward) { }

	public virtual void OnBack() { }

	[AsyncStateMachine(typeof(<OnBackButtonClick>d__11))]
	protected UniTaskVoid OnBackButtonClick(CancellationToken token) { }

	protected virtual void OnClose() { }

	protected override void OnContinueButtonClick() { }

	protected virtual void OnOpen() { }

	protected override void OnRepeatButtonClick() { }

	protected virtual void ResetWindow() { }

	protected abstract void SetupButtons() { }

	[AsyncStateMachine(typeof(<StartBattle>d__19))]
	protected UniTask StartBattle(CancellationToken token) { }

	[AsyncStateMachine(typeof(<WaitBack>d__12))]
	private UniTask WaitBack(CancellationToken token) { }

}

