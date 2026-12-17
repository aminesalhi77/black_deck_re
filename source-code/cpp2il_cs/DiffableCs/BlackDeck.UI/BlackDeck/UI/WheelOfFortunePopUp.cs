namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WheelOfFortunePopUp : BaseWindowWithData<WheelOfFortunePopUpData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public float progress; //Field offset: 0x10
		public float d; //Field offset: 0x14

		public <>c__DisplayClass48_0() { }

		internal float <CreateSoundTween>b__0() { }

		internal void <CreateSoundTween>b__1(float value) { }

	}

	[CompilerGenerated]
	private struct <ChangeWheel>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WheelOfFortunePopUp <>4__this; //Field offset: 0x18
		private bool <isGoldState>5__2; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SpinAsync>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WheelOfFortunePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private DataRequestWheelOfFortuneSpin <request>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestWheelOfFortuneSpin> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x48
		private Awaiter <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage wheelBackSilverImage; //Field offset: 0x120
	[SerializeField]
	private DownloadImage wheelBackGoldImage; //Field offset: 0x128
	[SerializeField]
	private WheelOfFortuneReward[] rewards; //Field offset: 0x130
	[SerializeField]
	private Transform[] wheels; //Field offset: 0x138
	[SerializeField]
	private Transform[] staticOrientationObjects; //Field offset: 0x140
	[SerializeField]
	private Image winSector; //Field offset: 0x148
	[SerializeField]
	private TimerUI timer; //Field offset: 0x150
	[SerializeField]
	[Space]
	private float duration; //Field offset: 0x158
	[SerializeField]
	private int rpm; //Field offset: 0x15C
	[SerializeField]
	private float changeDuration; //Field offset: 0x160
	[SerializeField]
	private AnimationCurve easing; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GameObject[] silverItems; //Field offset: 0x170
	[SerializeField]
	private GameObject[] goldItems; //Field offset: 0x178
	[SerializeField]
	[Space]
	private Transform wheelContainer; //Field offset: 0x180
	[SerializeField]
	private CanvasGroup bottomContainer; //Field offset: 0x188
	[SerializeField]
	private Transform closeButtonTransform; //Field offset: 0x190
	[SerializeField]
	[Space]
	private TMP_Text title; //Field offset: 0x198
	[SerializeField]
	private TMP_Text subtitle; //Field offset: 0x1A0
	[SerializeField]
	private TMP_Text silverSpinButtonLabel; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text goldSpinButtonLabel; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text goldSpinButtonPrice; //Field offset: 0x1B8
	[SerializeField]
	private TMP_Text timerLabel; //Field offset: 0x1C0
	[SerializeField]
	[Space]
	private ParticleSystem[] fireworks; //Field offset: 0x1C8
	private WheelOfFortuneShineEffect _shineEffect; //Field offset: 0x1D0
	private bool _isGoldSate; //Field offset: 0x1D8
	private UniTask _spinTask; //Field offset: 0x1E0
	private IFeatureWheelOfFortune _featureWheelOfFortune; //Field offset: 0x1F0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1F8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WheelOfFortunePopUp() { }

	[CompilerGenerated]
	private void <CreateSpinTween>b__39_0() { }

	protected virtual void AfterOpen() { }

	[AsyncStateMachine(typeof(<ChangeWheel>d__43))]
	private UniTask ChangeWheel() { }

	private Tween CreateHideTween() { }

	private Tween CreateShowTween() { }

	private Tween CreateSoundTween(float angle) { }

	private Tween CreateSpinTween(Vector3 endValue) { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	private bool IsGoldSate() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnRefreshTimerHandler(TimeSpan time) { }

	private void OnTweenUpdate() { }

	protected virtual void ResetWindow() { }

	private void SetState(bool isGoldState) { }

	private void SetupRewards(bool isGoldState) { }

	public void ShowInfoPopUp() { }

	private UniTask ShowReward(IReadOnlyList<IDataModelItem> items, CancellationToken token) { }

	public void Spin() { }

	[AsyncStateMachine(typeof(<SpinAsync>d__37))]
	private UniTask SpinAsync(CancellationToken token) { }

}

