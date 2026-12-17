namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseWindow : PoolElement, IBaseWindow, IPoolElement, ICleanNameProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Canvas, CanvasOrder> <>9__64_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal CanvasOrder <SetBaseFields>b__64_0(Canvas c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public BaseWindow <>4__this; //Field offset: 0x10
		public bool animated; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal IBaseWindow <Hide>g__Action|0() { }

	}

	[CompilerGenerated]
	private struct <OnDisableCanvases>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private class CanvasOrder
	{
		[Nullable(1)]
		public Canvas canvas; //Field offset: 0x10
		public int order; //Field offset: 0x18

		public CanvasOrder() { }

	}

	protected const float BackFadeEndValue = 0.85; //Field offset: 0x0
	[Header("General")]
	[SerializeField]
	protected RectTransform mainRect; //Field offset: 0x50
	[SerializeField]
	protected RectTransform popupRect; //Field offset: 0x58
	[SerializeField]
	protected Graphic backPanel; //Field offset: 0x60
	protected Canvas Canvas; //Field offset: 0x68
	protected CanvasScaler CanvasScaler; //Field offset: 0x70
	protected Camera MainCamera; //Field offset: 0x78
	private GameObject _gameObject; //Field offset: 0x80
	private Transform _transform; //Field offset: 0x88
	private RectTransform _rectTransform; //Field offset: 0x90
	private List<CanvasOrder> _canvases; //Field offset: 0x98
	private GraphicRaycaster _graphicRaycaster; //Field offset: 0xA0
	private readonly Color _backPanelColorOn; //Field offset: 0xA8
	private readonly Color _backPanelColorOff; //Field offset: 0xB8
	protected bool NoUseTimeScale; //Field offset: 0xC8
	private bool _isCanvasEnable; //Field offset: 0xC9
	private bool _isAntiTapPanel; //Field offset: 0xCA
	private Tween _fadeTween; //Field offset: 0xD0
	private Tween _scaleTween; //Field offset: 0xD8
	private Tween _timerTween; //Field offset: 0xE0
	private DateTime _openWindowTime; //Field offset: 0xE8
	private bool _isHideEnable; //Field offset: 0xF0
	private readonly Vector3 _startAnimationScale; //Field offset: 0xF4
	private readonly Color32 _startAnimationColorBackPanel; //Field offset: 0x100
	[CompilerGenerated]
	private TimeSpan <WindowLiveTime>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private bool <Visible>k__BackingField; //Field offset: 0x110

	public override string Name
	{
		 get { } //Length: 32
	}

	protected override SoundName SoundClose
	{
		 get { } //Length: 8
	}

	protected override SoundName SoundShow
	{
		 get { } //Length: 8
	}

	public private override bool Visible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override TimeSpan WindowLiveTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public abstract WindowType WindowType
	{
		 get { } //Length: 0
	}

	protected BaseWindow() { }

	public override void AddData(WindowData data) { }

	protected override void AfterClose() { }

	protected override void AfterOpen() { }

	protected override void AnimationHide(bool animated = true) { }

	protected override void AnimationShow(bool animated = true) { }

	public override void DisableCanvases() { }

	public void DisableFadeAnimation() { }

	public override void EnableCanvases() { }

	public override void FastHide() { }

	public override string get_Name() { }

	protected override SoundName get_SoundClose() { }

	protected override SoundName get_SoundShow() { }

	[CompilerGenerated]
	public override bool get_Visible() { }

	[CompilerGenerated]
	public override TimeSpan get_WindowLiveTime() { }

	public abstract WindowType get_WindowType() { }

	public override void Hide(bool animated = true) { }

	private void HideWindow(bool animated = true) { }

	public override void OnBack() { }

	protected override void OnClose() { }

	public virtual void OnCreate() { }

	[AsyncStateMachine(typeof(<OnDisableCanvases>d__63))]
	private UniTaskVoid OnDisableCanvases(CancellationToken token) { }

	protected override void OnOpen() { }

	private void OnRectTransformDimensionsChange() { }

	public override void OnVisible() { }

	protected override void ResetWindow() { }

	[CompilerGenerated]
	private void set_Visible(bool value) { }

	[CompilerGenerated]
	private void set_WindowLiveTime(TimeSpan value) { }

	public override void SetAsLastSibling() { }

	private void SetBaseFields() { }

	public override void SetOrderCanvases(int order) { }

	public override void SetParent(Transform parent, bool worldPositionStays = false) { }

	public override void Show(bool animated = true, bool noUseTimeScale = false) { }

	private void StopAnimations() { }

	protected void StopFadeAnimation() { }

	private void UpdateMainRectSize() { }

}

