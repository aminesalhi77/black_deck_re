namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Scrollrect Conflict Manager")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class ScrollConflictManager : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	[Tooltip("The parent ScrollRect control hosting this ScrollSnap")]
	public ScrollRect ParentScrollRect; //Field offset: 0x20
	[Tooltip("The parent ScrollSnap control hosting this Scroll Snap.\nIf left empty, it will use the ScrollSnap of the ParentScrollRect")]
	private ScrollSnapBase ParentScrollSnap; //Field offset: 0x28
	private ScrollRect _myScrollRect; //Field offset: 0x30
	private IBeginDragHandler[] _beginDragHandlers; //Field offset: 0x38
	private IEndDragHandler[] _endDragHandlers; //Field offset: 0x40
	private IDragHandler[] _dragHandlers; //Field offset: 0x48
	private bool scrollOther; //Field offset: 0x50
	private bool scrollOtherHorizontally; //Field offset: 0x51

	public ScrollConflictManager() { }

	private void AssignScrollRectHandlers() { }

	private void Awake() { }

	private void InitialiseConflictManager() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	public void SetParentScrollRect(ScrollRect parentScrollRect) { }

	private void Start() { }

}

