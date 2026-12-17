namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Window Base")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class UIWindowBase : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public static bool ResetCoords; //Field offset: 0x0
	private bool _isDragging; //Field offset: 0x20
	private Vector3 m_originalCoods; //Field offset: 0x24
	private Canvas m_canvas; //Field offset: 0x30
	private RectTransform m_canvasRectTransform; //Field offset: 0x38
	[Tooltip("Number of pixels of the window that must stay inside the canvas view.")]
	public int KeepWindowInCanvas; //Field offset: 0x40
	[Tooltip("The transform that is moved when dragging, can be left empty in which case its own transform is used.")]
	public RectTransform RootTransform; //Field offset: 0x48

	public UIWindowBase() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void resetCoordinatePosition() { }

	private Vector3 ScreenToCanvas(Vector3 screenPosition) { }

	private void Start() { }

	private void Update() { }

}

