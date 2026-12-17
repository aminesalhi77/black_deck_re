namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialWindow : BaseWindow, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<TutorialItem, Single> <>9__17_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<TutorialItem, Single> <>9__17_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal float <GetItems>b__17_0(TutorialItem item) { }

		[NullableContext(0)]
		internal float <GetItems>b__17_1(TutorialItem item) { }

	}

	[CompilerGenerated]
	private struct <CleanupAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TutorialWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		private List<ValueTuple`2<Boolean, TutorialItem>> <items>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Setup>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TutorialWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IConfigTutorialStep step; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _ANIMATION_DURATION = 0.25; //Field offset: 0x0
	[SerializeField]
	protected Graphic backPanel2; //Field offset: 0x118
	[CompilerGenerated]
	private bool <IsAnimated>k__BackingField; //Field offset: 0x120
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly List<ValueTuple`2<Boolean, TutorialItem>> _items; //Field offset: 0x128
	private readonly List<PoolElement> _elements; //Field offset: 0x130
	private IConfigTutorialStep _step; //Field offset: 0x138
	private bool _isOpened; //Field offset: 0x140
	private Tween _fadeTween; //Field offset: 0x148

	public private bool IsAnimated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TutorialWindow() { }

	[CompilerGenerated]
	private void <AnimationHide>b__20_0() { }

	[CompilerGenerated]
	private void <AnimationShow>b__19_0() { }

	[CompilerGenerated]
	private void <Setup>b__23_0() { }

	[CompilerGenerated]
	private void <Setup>b__23_1() { }

	[CompilerGenerated]
	private void <Setup>b__23_2() { }

	[CompilerGenerated]
	private void <Setup>b__23_3() { }

	protected virtual void AnimationHide(bool animated = true) { }

	protected virtual void AnimationShow(bool animated = true) { }

	private void Cleanup() { }

	[AsyncStateMachine(typeof(<CleanupAsync>d__15))]
	private UniTask CleanupAsync(CancellationToken token) { }

	[CompilerGenerated]
	public bool get_IsAnimated() { }

	public virtual WindowType get_WindowType() { }

	private List<TutorialItem> GetItems(Camera cam) { }

	private bool HasItems(IReadOnlyList<TutorialItem> uiItems, IReadOnlyList<IConfigTutorialItem> configItems) { }

	public bool IsNeedSetup(IConfigTutorialStep step) { }

	public virtual void OnBack() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void RemoveCanvases() { }

	[CompilerGenerated]
	private void set_IsAnimated(bool value) { }

	[AsyncStateMachine(typeof(<Setup>d__23))]
	public UniTask Setup(IConfigTutorialStep step, CancellationToken token) { }

}

