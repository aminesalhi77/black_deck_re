namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class Scroller : UIBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler
{
	[Nullable(0)]
	private class AutoScrollState
	{
		public bool Enable; //Field offset: 0x10
		public bool Elastic; //Field offset: 0x11
		public float Duration; //Field offset: 0x14
		public EasingFunction EasingFunction; //Field offset: 0x18
		public float StartTime; //Field offset: 0x20
		public float EndPosition; //Field offset: 0x24
		public Action OnComplete; //Field offset: 0x28

		public AutoScrollState() { }

		public void Complete() { }

		public void Reset() { }

	}

	[NullableContext(0)]
	private class Snap
	{
		public bool Enable; //Field offset: 0x10
		public float VelocityThreshold; //Field offset: 0x14
		public float Duration; //Field offset: 0x18
		public Ease Easing; //Field offset: 0x1C

		public Snap() { }

	}

	private static readonly EasingFunction DefaultEasingFunction; //Field offset: 0x0
	[SerializeField]
	private RectTransform viewport; //Field offset: 0x20
	[SerializeField]
	private ScrollDirection scrollDirection; //Field offset: 0x28
	[SerializeField]
	private MovementType movementType; //Field offset: 0x2C
	[SerializeField]
	private float elasticity; //Field offset: 0x30
	[SerializeField]
	private float scrollSensitivity; //Field offset: 0x34
	[SerializeField]
	private bool inertia; //Field offset: 0x38
	[SerializeField]
	private float decelerationRate; //Field offset: 0x3C
	[SerializeField]
	private Snap snap; //Field offset: 0x40
	[SerializeField]
	private bool draggable; //Field offset: 0x48
	[SerializeField]
	private Scrollbar scrollbar; //Field offset: 0x50
	private readonly AutoScrollState autoScrollState; //Field offset: 0x58
	private Action<Single> onValueChanged; //Field offset: 0x60
	private Action<Int32> onSelectionChanged; //Field offset: 0x68
	private Vector2 beginDragPointerPosition; //Field offset: 0x70
	private float scrollStartPosition; //Field offset: 0x78
	private float prevPosition; //Field offset: 0x7C
	private float currentPosition; //Field offset: 0x80
	private int totalCount; //Field offset: 0x84
	private bool hold; //Field offset: 0x88
	private bool scrolling; //Field offset: 0x89
	private bool dragging; //Field offset: 0x8A
	private float velocity; //Field offset: 0x8C

	public float DecelerationRate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Draggable
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public float Elasticity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Inertia
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public MovementType MovementType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float Position
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public Scrollbar Scrollbar
	{
		 get { } //Length: 8
	}

	public ScrollDirection ScrollDirection
	{
		 get { } //Length: 8
	}

	public float ScrollSensitivity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool SnapEnabled
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public float ViewportSize
	{
		 get { } //Length: 48
	}

	private static Scroller() { }

	public Scroller() { }

	[CompilerGenerated]
	private void <Start>b__55_0(float x) { }

	private float CalculateMovementAmount(float sourcePosition, float destPosition) { }

	private float CalculateOffset(float position) { }

	private float CircularPosition(float p, int size) { }

	public float get_DecelerationRate() { }

	public bool get_Draggable() { }

	public float get_Elasticity() { }

	public bool get_Inertia() { }

	public MovementType get_MovementType() { }

	public float get_Position() { }

	public Scrollbar get_Scrollbar() { }

	public ScrollDirection get_ScrollDirection() { }

	public float get_ScrollSensitivity() { }

	public bool get_SnapEnabled() { }

	public float get_ViewportSize() { }

	public MovementDirection GetMovementDirection(int sourceIndex, int destIndex) { }

	public void JumpTo(int index) { }

	public void OnSelectionChanged(Action<Int32> callback) { }

	public void OnValueChanged(Action<Single> callback) { }

	private float RubberDelta(float overStretching, float viewSize) { }

	public void ScrollTo(float position, float duration, Action onComplete = null) { }

	public void ScrollTo(float position, float duration, Ease easing, Action onComplete = null) { }

	public void ScrollTo(float position, float duration, EasingFunction easingFunction, Action onComplete = null) { }

	public void set_DecelerationRate(float value) { }

	public void set_Draggable(bool value) { }

	public void set_Elasticity(float value) { }

	public void set_Inertia(bool value) { }

	public void set_MovementType(MovementType value) { }

	public void set_Position(float value) { }

	public void set_ScrollSensitivity(float value) { }

	public void set_SnapEnabled(bool value) { }

	public void SetTotalCount(int totalCount) { }

	protected virtual void Start() { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IScrollHandler.OnScroll(PointerEventData eventData) { }

	private void Update() { }

	private void UpdatePosition(float position, bool updateScrollbar = true) { }

	private void UpdateSelection(int index) { }

}

