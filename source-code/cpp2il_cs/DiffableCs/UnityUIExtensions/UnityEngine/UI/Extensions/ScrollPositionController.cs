namespace UnityEngine.UI.Extensions;

public class ScrollPositionController : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private class AutoScrollState
	{
		public bool Enable; //Field offset: 0x10
		public bool Elastic; //Field offset: 0x11
		public float Duration; //Field offset: 0x14
		public float StartTime; //Field offset: 0x18
		public float EndScrollPosition; //Field offset: 0x1C

		public AutoScrollState() { }

		public void Reset() { }

	}

	private enum MovementType
	{
		Unrestricted = 0,
		Elastic = 1,
		Clamped = 2,
	}

	private enum ScrollDirection
	{
		Vertical = 0,
		Horizontal = 1,
	}

	private struct Snap
	{
		public bool Enable; //Field offset: 0x0
		public float VelocityThreshold; //Field offset: 0x4
		public float Duration; //Field offset: 0x8

	}

	[Nullable(1)]
	[SerializeField]
	private RectTransform viewport; //Field offset: 0x20
	[SerializeField]
	private ScrollDirection directionOfRecognize; //Field offset: 0x28
	[SerializeField]
	private MovementType movementType; //Field offset: 0x2C
	[SerializeField]
	private float elasticity; //Field offset: 0x30
	[SerializeField]
	private float scrollSensitivity; //Field offset: 0x34
	[SerializeField]
	private bool inertia; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Only used when inertia is enabled")]
	private float decelerationRate; //Field offset: 0x3C
	[SerializeField]
	[Tooltip("Only used when inertia is enabled")]
	private Snap snap; //Field offset: 0x40
	[SerializeField]
	private int dataCount; //Field offset: 0x4C
	[Nullable(1)]
	private readonly AutoScrollState autoScrollState; //Field offset: 0x50
	[Nullable(1)]
	private Action<Single> onUpdatePosition; //Field offset: 0x58
	[Nullable(1)]
	private Action<Int32> onItemSelected; //Field offset: 0x60
	private Vector2 pointerStartLocalPosition; //Field offset: 0x68
	private float dragStartScrollPosition; //Field offset: 0x70
	private float prevScrollPosition; //Field offset: 0x74
	private float currentScrollPosition; //Field offset: 0x78
	private bool dragging; //Field offset: 0x7C
	private float velocity; //Field offset: 0x80

	public ScrollPositionController() { }

	private int CalculateClosestIndex(int index) { }

	private int CalculateDestinationIndex(int index) { }

	private float CalculateOffset(float position) { }

	private float EaseInOutCubic(float start, float end, float value) { }

	private float GetCircularPosition(float position, int length) { }

	private float GetViewportSize() { }

	private void ItemSelected(int index) { }

	public void JumpTo(int index) { }

	[NullableContext(1)]
	public void OnItemSelected(Action<Int32> onItemSelected) { }

	[NullableContext(1)]
	public void OnUpdatePosition(Action<Single> onUpdatePosition) { }

	private float RubberDelta(float overStretching, float viewSize) { }

	public void ScrollTo(int index, float duration) { }

	public void SetDataCount(int dataCount) { }

	[NullableContext(1)]
	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

	private void Update() { }

	private void UpdatePosition(float position) { }

}

