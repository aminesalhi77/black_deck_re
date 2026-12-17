namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UIScrollToSelection")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class UIScrollToSelection : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ScrollToPosition>d__40 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UIScrollToSelection <>4__this; //Field offset: 0x20
		public Vector2 targetPosition; //Field offset: 0x28
		public float speed; //Field offset: 0x30
		private Vector2 <currentPosition2D>5__2; //Field offset: 0x34
		private float <horizontalSpeed>5__3; //Field offset: 0x3C
		private float <verticalSpeed>5__4; //Field offset: 0x40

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
		public <ScrollToPosition>d__40(int <>1__state) { }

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

	[Flags]
	[NullableContext(0)]
	internal enum Axis
	{
		NONE = 0,
		HORIZONTAL = 1,
		VERTICAL = 16,
		ANY = 17,
	}

	[Flags]
	[NullableContext(0)]
	internal enum MouseButton
	{
		NONE = 0,
		LEFT = 1,
		RIGHT = 16,
		MIDDLE = 256,
		ANY = 273,
	}

	[NullableContext(0)]
	internal enum ScrollMethod
	{
		MOVE_TOWARDS = 0,
		LERP = 1,
	}

	[Header("[ References ]")]
	[SerializeField]
	[Tooltip("View (boundaries/mask) rect transform. Used to check if automatic scroll to selection is required.")]
	private RectTransform viewportRectTransform; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Scroll rect used to reach selected element.")]
	private ScrollRect targetScrollRect; //Field offset: 0x28
	[Header("[ Scrolling ]")]
	[SerializeField]
	[Tooltip("Allow automatic scrolling only on these axes.")]
	private Axis scrollAxes; //Field offset: 0x30
	[SerializeField]
	[Tooltip("MOVE_TOWARDS: stiff movement, LERP: smoothed out movement")]
	private ScrollMethod usedScrollMethod; //Field offset: 0x34
	[SerializeField]
	private float scrollSpeed; //Field offset: 0x38
	[SerializeField]
	[Space(5)]
	[Tooltip("Scroll speed used when element to select is out of \"JumpOffsetThreshold\" range")]
	private float endOfListJumpScrollSpeed; //Field offset: 0x3C
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("If next element to scroll to is located over this screen percentage, use \"EndOfListJumpScrollSpeed\" to reach this element faster.")]
	private float jumpOffsetThreshold; //Field offset: 0x40
	[Header("[ Input ]")]
	[SerializeField]
	private MouseButton cancelScrollMouseButtons; //Field offset: 0x44
	[SerializeField]
	private KeyCode[] cancelScrollKeys; //Field offset: 0x48
	private Vector3[] viewRectCorners; //Field offset: 0x50
	private Vector3[] selectedElementCorners; //Field offset: 0x58
	private RectTransform scrollRectContentTransform; //Field offset: 0x60
	private GameObject lastCheckedSelection; //Field offset: 0x68
	private Coroutine animationCoroutine; //Field offset: 0x70

	public KeyCode[] CancelScrollKeys
	{
		 get { } //Length: 8
	}

	public MouseButton CancelScrollMouseButtons
	{
		 get { } //Length: 8
	}

	public float EndOfListJumpScrollSpeed
	{
		 get { } //Length: 8
	}

	public float JumpOffsetThreshold
	{
		 get { } //Length: 8
	}

	public Axis ScrollAxes
	{
		 get { } //Length: 8
	}

	public float ScrollSpeed
	{
		 get { } //Length: 8
	}

	public ScrollRect TargetScrollRect
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ScrollMethod UsedScrollMethod
	{
		 get { } //Length: 8
	}

	public RectTransform ViewRectTransform
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UIScrollToSelection() { }

	protected void Awake() { }

	private bool CheckIfScrollInterrupted() { }

	public KeyCode[] get_CancelScrollKeys() { }

	public MouseButton get_CancelScrollMouseButtons() { }

	public float get_EndOfListJumpScrollSpeed() { }

	public float get_JumpOffsetThreshold() { }

	public Axis get_ScrollAxes() { }

	public float get_ScrollSpeed() { }

	public ScrollRect get_TargetScrollRect() { }

	public ScrollMethod get_UsedScrollMethod() { }

	public RectTransform get_ViewRectTransform() { }

	protected void LateUpdate() { }

	private float MoveTowardsValue(float from, float to, float delta, ScrollMethod method) { }

	protected void Reset() { }

	[IteratorStateMachine(typeof(<ScrollToPosition>d__40))]
	private IEnumerator ScrollToPosition(Vector2 targetPosition, float speed) { }

	private void ScrollToSelection(GameObject selection) { }

	public void set_TargetScrollRect(ScrollRect value) { }

	public void set_ViewRectTransform(RectTransform value) { }

	private void TryToScrollToSelection() { }

	private void ValidateReferences() { }

}

