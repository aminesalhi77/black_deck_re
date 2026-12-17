namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LuckyBoardPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TweenCallback <>9__28_1; //Field offset: 0x8
		[Nullable(0)]
		public static TweenCallback <>9__28_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IGameItemWeight, Single> <>9__29_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <CreateSpinTween>b__28_1() { }

		internal void <CreateSpinTween>b__28_2() { }

		[NullableContext(0)]
		internal float <UpdateBord>b__29_0(IGameItemWeight gameItemWeight) { }

	}

	[CompilerGenerated]
	private struct <Spin>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LuckyBoardPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <rewardId>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Int32> <>u__1; //Field offset: 0x30
		private int <winSlotId>5__3; //Field offset: 0x40
		private TaskAwaiter <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestLuckyBoardSpinResult> <>u__3; //Field offset: 0x50
		private Awaiter <>u__4; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<Int32> _winSlotsId; //Field offset: 0x118
	[SerializeField]
	[Space]
	private TMP_Text title; //Field offset: 0x120
	[SerializeField]
	private TMP_Text spinButtonLabel; //Field offset: 0x128
	[SerializeField]
	private TMP_Text chanceTitle; //Field offset: 0x130
	[SerializeField]
	private TMP_Text chanceLabel; //Field offset: 0x138
	[SerializeField]
	private TMP_Text skipButtonLabel; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CanvasGroup bottomCanvasGroup; //Field offset: 0x148
	[SerializeField]
	private RectTransform spinButtonRect; //Field offset: 0x150
	[SerializeField]
	private GameObject skipButton; //Field offset: 0x158
	[SerializeField]
	private ParticleSystem fxUp; //Field offset: 0x160
	[SerializeField]
	private Image lightUp; //Field offset: 0x168
	[SerializeField]
	[Space]
	private LuckyBoardSlot[] slots; //Field offset: 0x170
	[SerializeField]
	private Image[] pointsGlow; //Field offset: 0x178
	[SerializeField]
	[Space]
	private ParticleSystem[] fireworks; //Field offset: 0x180
	private bool _isTouchAvailable; //Field offset: 0x188
	private IFeatureLuckyBoard _featureLuckyBoard; //Field offset: 0x190
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x198
	private List<Int32> _randomIds; //Field offset: 0x1A0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LuckyBoardPopUp() { }

	[CompilerGenerated]
	private void <CreateSpinTween>b__28_0() { }

	private Tween CreatePointsTween(int winSlotId) { }

	private Tween CreateSpinTween(int winSlotId) { }

	public virtual WindowType get_WindowType() { }

	public string GetSpinLabel() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnSkipClick() { }

	public void OnSpinClick() { }

	protected virtual void ResetWindow() { }

	private void SetChanceColor(Color color) { }

	private void SetChanceLabel(float value) { }

	private void SetChanceLabel(string localizationKey, Color color) { }

	private UniTask ShowReward(IReadOnlyList<IDataModelItem> items, CancellationToken token) { }

	[AsyncStateMachine(typeof(<Spin>d__26))]
	public UniTask Spin(CancellationToken token) { }

	private void UpdateBord() { }

}

