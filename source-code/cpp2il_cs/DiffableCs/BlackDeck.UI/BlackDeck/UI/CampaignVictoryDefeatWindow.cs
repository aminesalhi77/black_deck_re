namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CampaignVictoryDefeatWindow : StageVictoryDefeatWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal void <GoPreBattle>b__1() { }

		internal bool <GoPreBattle>b__2() { }

	}

	[CompilerGenerated]
	private struct <GoPreBattle>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public CampaignVictoryDefeatWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitPreBattle>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CampaignVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private SubscribeButton subscribeButton; //Field offset: 0x230
	[SerializeField]
	private XPBoostMapButton xpBoostButton; //Field offset: 0x238
	[SerializeField]
	[Space]
	protected CampaignStarsPanel starsPanel; //Field offset: 0x240
	[SerializeField]
	protected CanvasGroup starsInfoButton; //Field offset: 0x248
	private IFeatureRank _featureRank; //Field offset: 0x250

	public CampaignVictoryDefeatWindow() { }

	[CompilerGenerated]
	private void <AnimationStage6>g__Action|15_0() { }

	[CompilerGenerated]
	private void <GoPreBattle>g__Action|12_0() { }

	[CompilerGenerated]
	private void <OnOpen>b__5_0() { }

	[CompilerGenerated]
	private void <OnOpen>b__5_1() { }

	[CompilerGenerated]
	private bool <WaitPreBattle>b__13_0() { }

	protected virtual void AfterOpen() { }

	protected virtual void AnimationStage6() { }

	[AsyncStateMachine(typeof(<GoPreBattle>d__12))]
	private UniTaskVoid GoPreBattle(CancellationToken token) { }

	public virtual void OnBack() { }

	protected virtual void OnContinueButtonClick() { }

	public void OnInfoButtonClick() { }

	protected virtual void OnOpen() { }

	protected virtual void OnRepeatButtonClick() { }

	protected virtual void ResetWindow() { }

	protected virtual void SetupAdReward(bool isChangeState) { }

	protected virtual void SetupButtons() { }

	protected virtual void UpTimeScale() { }

	[AsyncStateMachine(typeof(<WaitPreBattle>d__13))]
	private UniTaskVoid WaitPreBattle(CancellationToken token) { }

}

