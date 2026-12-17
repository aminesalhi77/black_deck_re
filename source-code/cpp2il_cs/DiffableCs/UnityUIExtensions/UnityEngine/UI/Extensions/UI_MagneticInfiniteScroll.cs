namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Magnetic Infinite Scroll")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class UI_MagneticInfiniteScroll : UI_InfiniteScroll, IDragHandler, IEventSystemHandler, IEndDragHandler, IScrollHandler
{
	[CompilerGenerated]
	private sealed class <SetInitContent>d__25 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UI_MagneticInfiniteScroll <>4__this; //Field offset: 0x20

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
		public <SetInitContent>d__25(int <>1__state) { }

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

	[CompilerGenerated]
	private Action<GameObject> OnNewSelect; //Field offset: 0x80
	[SerializeField]
	[Tooltip("The pointer to the pivot, the visual element for centering objects.")]
	private RectTransform pivot; //Field offset: 0x88
	[SerializeField]
	[Tooltip("The maximum speed that allows you to activate the magnet to center on the pivot")]
	private float maxSpeedForMagnetic; //Field offset: 0x90
	[SerializeField]
	[Tooltip("The index of the object which must be initially centered")]
	private int indexStart; //Field offset: 0x94
	[SerializeField]
	[Tooltip("The time to decelerate and aim to the pivot")]
	private float timeForDeceleration; //Field offset: 0x98
	private float _pastPositionMouseSpeed; //Field offset: 0x9C
	private float _initMovementDirection; //Field offset: 0xA0
	private float _pastPosition; //Field offset: 0xA4
	private float _currentSpeed; //Field offset: 0xA8
	private float _stopValue; //Field offset: 0xAC
	private readonly float _waitForContentSet; //Field offset: 0xB0
	private float _currentTime; //Field offset: 0xB4
	private int _nearestIndex; //Field offset: 0xB8
	private bool _useMagnetic; //Field offset: 0xBC
	private bool _isStopping; //Field offset: 0xBD
	private bool _isMovement; //Field offset: 0xBE
	[CompilerGenerated]
	private readonly List<RectTransform> <Items>k__BackingField; //Field offset: 0xC0

	public event Action<GameObject> OnNewSelect
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public List<RectTransform> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UI_MagneticInfiniteScroll() { }

	[CompilerGenerated]
	public void add_OnNewSelect(Action<GameObject> value) { }

	protected virtual void Awake() { }

	private void FinishPrepareMovement() { }

	[CompilerGenerated]
	public List<RectTransform> get_Items() { }

	private float GetAnchoredPositionForPivot(int index) { }

	private float GetRightAxis(Vector2 vector) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	public override void OnScroll(PointerEventData eventData) { }

	[CompilerGenerated]
	public void remove_OnNewSelect(Action<GameObject> value) { }

	public void SetContentInPivot(int index) { }

	[IteratorStateMachine(typeof(<SetInitContent>d__25))]
	private IEnumerator SetInitContent() { }

	public virtual void SetNewItems(ref List<Transform>& newItems) { }

	private void Update() { }

}

