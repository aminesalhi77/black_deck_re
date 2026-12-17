namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaVictoryDefeatWindow : VictoryDefeatWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <Continue>b__1() { }

		internal bool <Continue>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass14_1() { }

		internal void <Continue>b__3() { }

		internal bool <Continue>b__4() { }

	}

	[CompilerGenerated]
	private struct <Continue>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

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
		public ArenaVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitHide>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Additional fields")]
	[SerializeField]
	private LeaderboardRankPanel panelEnemy; //Field offset: 0x1F0
	[SerializeField]
	private LeaderboardRankPanel panelUser; //Field offset: 0x1F8
	[SerializeField]
	[Space]
	private GameObject continueButton; //Field offset: 0x200
	[SerializeField]
	protected TextMeshProUGUI continueButtonText; //Field offset: 0x208
	private IFeatureArena _featureArena; //Field offset: 0x210
	[CompilerGenerated]
	private bool <IsWaitContinue>k__BackingField; //Field offset: 0x218

	public bool IsWaitContinue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public ArenaVictoryDefeatWindow() { }

	[CompilerGenerated]
	private void <Continue>g__Action|14_0() { }

	[CompilerGenerated]
	private bool <WaitHide>b__15_0() { }

	[CompilerGenerated]
	private bool <WaitHide>b__15_1() { }

	protected virtual void AfterOpen() { }

	protected virtual void AnimationStage7() { }

	[AsyncStateMachine(typeof(<Continue>d__14))]
	private UniTaskVoid Continue(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ContinueButtonDelay>d__20))]
	private UniTask ContinueButtonDelay(CancellationToken token) { }

	[CompilerGenerated]
	public bool get_IsWaitContinue() { }

	public virtual void OnBack() { }

	protected override void OnContinueButtonClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[CompilerGenerated]
	public void set_IsWaitContinue(bool value) { }

	protected virtual void SetupAdReward(bool isChangeState) { }

	private void SetupContunieButton() { }

	[AsyncStateMachine(typeof(<WaitHide>d__15))]
	private UniTaskVoid WaitHide(CancellationToken token) { }

}

