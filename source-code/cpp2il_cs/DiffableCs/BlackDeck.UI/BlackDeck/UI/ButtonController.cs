namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasRenderer))]
public abstract class ButtonController : Graphic, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private sealed class <OnPressed>d__43 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ButtonController <>4__this; //Field offset: 0x20
		private float <delay>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <OnPressed>d__43(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const float LONG_TAP_PRESSED_DELAY_MIN = 0.03; //Field offset: 0x0
	private const float LONG_TAP_PRESSED_DELAY = 0.2; //Field offset: 0x0
	private const float LONG_TAP_DELAY = 0.3; //Field offset: 0x0
	private const float LONG_TAP_PRESSED_DELAY_DELTA = 0.015; //Field offset: 0x0
	[SerializeField]
	[Space]
	private UnityEvent onClick; //Field offset: 0xA8
	[SerializeField]
	private UnityEvent onPress; //Field offset: 0xB0
	[SerializeField]
	private UnityEvent onPressed; //Field offset: 0xB8
	[Header("Pressed Options")]
	[SerializeField]
	private bool isEqualPressedDelay; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <IsEnable>k__BackingField; //Field offset: 0xC1
	[CompilerGenerated]
	private bool <TapPressBlock>k__BackingField; //Field offset: 0xC2
	[CompilerGenerated]
	private bool <LongTapPressBlock>k__BackingField; //Field offset: 0xC3
	private bool _isPointerDown; //Field offset: 0xC4
	private bool _longPressTriggered; //Field offset: 0xC5
	private bool _longPressInvoke; //Field offset: 0xC6
	private float _longTapPressBlockTime; //Field offset: 0xC8
	private List<Graphic> _childrenGraphics; //Field offset: 0xD0
	private IFeatureTutorial _featureTutorial; //Field offset: 0xD8
	private IEnumerator _onPressedCoroutine; //Field offset: 0xE0
	[Nullable(2)]
	private IFeatureSentry _featureSentry; //Field offset: 0xE8

	public private bool IsEnable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsIgnoreClick
	{
		 get { } //Length: 8
	}

	public bool LongTapPressBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public UnityEvent OnClick
	{
		 get { } //Length: 8
	}

	public UnityEvent OnPress
	{
		 get { } //Length: 8
	}

	public bool TapPressBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	protected ButtonController() { }

	public void AddChildrenGraphics(Transform component) { }

	protected virtual void Awake() { }

	[CompilerGenerated]
	public bool get_IsEnable() { }

	public override bool get_IsIgnoreClick() { }

	[CompilerGenerated]
	public bool get_LongTapPressBlock() { }

	public UnityEvent get_OnClick() { }

	public UnityEvent get_OnPress() { }

	[CompilerGenerated]
	public bool get_TapPressBlock() { }

	private void GetChildrenGraphics() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<OnPressed>d__43))]
	private IEnumerator OnPressed() { }

	public void RemoveChildrenGraphics(Transform component) { }

	[CompilerGenerated]
	private void set_IsEnable(bool value) { }

	[CompilerGenerated]
	public void set_LongTapPressBlock(bool value) { }

	[CompilerGenerated]
	public void set_TapPressBlock(bool value) { }

	private void SetChildrenRaycastTarget(bool value) { }

	public void SetEnable(bool enable) { }

	private bool StopPress() { }

	private void StopPressedStopCoroutine() { }

	private void Update() { }

}

