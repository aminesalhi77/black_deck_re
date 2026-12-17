namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform), typeof(LayoutElement))]
public class ReorderableListElement : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	[SerializeField]
	[Tooltip("Can this element be dragged?")]
	private bool IsGrabbable; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Can this element be transfered to another list")]
	private bool _isTransferable; //Field offset: 0x21
	[SerializeField]
	[Tooltip("Can this element be dropped in space?")]
	private bool isDroppableInSpace; //Field offset: 0x22
	private readonly List<RaycastResult> _raycastResults; //Field offset: 0x28
	private ReorderableList _currentReorderableListRaycasted; //Field offset: 0x30
	private int _fromIndex; //Field offset: 0x38
	private RectTransform _draggingObject; //Field offset: 0x40
	private LayoutElement _draggingObjectLE; //Field offset: 0x48
	private Vector2 _draggingObjectOriginalSize; //Field offset: 0x50
	private RectTransform _fakeElement; //Field offset: 0x58
	private LayoutElement _fakeElementLE; //Field offset: 0x60
	private int _displacedFromIndex; //Field offset: 0x68
	private RectTransform _displacedObject; //Field offset: 0x70
	private LayoutElement _displacedObjectLE; //Field offset: 0x78
	private Vector2 _displacedObjectOriginalSize; //Field offset: 0x80
	private ReorderableList _displacedObjectOriginList; //Field offset: 0x88
	private bool _isDragging; //Field offset: 0x90
	private RectTransform _rect; //Field offset: 0x98
	private ReorderableList _reorderableList; //Field offset: 0xA0
	private CanvasGroup _canvasGroup; //Field offset: 0xA8
	internal bool isValid; //Field offset: 0xB0

	public bool IsTransferable
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public ReorderableListElement() { }

	private void CancelDrag() { }

	private void displaceElement(int targetIndex, Transform displaced) { }

	public void finishDisplacingElement() { }

	public bool get_IsTransferable() { }

	public void Init(ReorderableList reorderableList) { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void RefreshSizes() { }

	private void revertDisplacedElement() { }

	public void set_IsTransferable(bool value) { }

}

