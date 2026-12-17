namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerVictoryWindow : VictoryDefeatWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal void <Continue>b__1() { }

		internal bool <Continue>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass17_1() { }

		internal void <Continue>b__3() { }

		internal bool <Continue>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public int index; //Field offset: 0x10
		[Nullable(0)]
		public TowerVictoryWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <SetDot>b__0() { }

		internal void <SetDot>g__Action|1(int position) { }

	}

	[CompilerGenerated]
	private struct <Continue>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TowerVictoryWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProgressBarAnimation>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TowerVictoryWindow <>4__this; //Field offset: 0x18
		private int <iterations>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitContinue>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TowerVictoryWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Additional fields")]
	[SerializeField]
	[Space]
	private TMP_Text continueButtonText; //Field offset: 0x1F0
	[SerializeField]
	[Space]
	private TMP_Text startIndexText; //Field offset: 0x1F8
	[SerializeField]
	private TMP_Text finishIndexText; //Field offset: 0x200
	[SerializeField]
	[Space]
	private RectTransform arrowTransform; //Field offset: 0x208
	[SerializeField]
	private TMP_Text floorText; //Field offset: 0x210
	[SerializeField]
	private GameObject newBestGameObject; //Field offset: 0x218
	[SerializeField]
	[Space]
	private List<ScaleSwapImageAnimation> dots; //Field offset: 0x220
	private IFeatureResources _featureResources; //Field offset: 0x228
	private IFeatureBattle _featureBattle; //Field offset: 0x230
	private IFeatureTower _featureTower; //Field offset: 0x238
	private bool _close; //Field offset: 0x240

	public TowerVictoryWindow() { }

	[CompilerGenerated]
	private void <Continue>g__Action|17_0() { }

	[CompilerGenerated]
	private bool <WaitContinue>b__18_0() { }

	protected virtual void AfterOpen() { }

	protected virtual void AnimationStage7() { }

	[AsyncStateMachine(typeof(<Continue>d__17))]
	private UniTaskVoid Continue(CancellationToken token) { }

	public virtual void OnBack() { }

	protected virtual void OnClose() { }

	protected override void OnContinueButtonClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<ProgressBarAnimation>d__20))]
	private UniTask ProgressBarAnimation() { }

	protected virtual void ResetWindow() { }

	private void SetDot(int index) { }

	[AsyncStateMachine(typeof(<WaitContinue>d__18))]
	private UniTaskVoid WaitContinue(CancellationToken token) { }

}

