namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Re-orderable list")]
[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ReorderableList : MonoBehaviour
{
	[Nullable(0)]
	internal struct ReorderableListEventStruct
	{
		public GameObject DroppedObject; //Field offset: 0x0
		public int FromIndex; //Field offset: 0x8
		public ReorderableList FromList; //Field offset: 0x10
		public bool IsAClone; //Field offset: 0x18
		public GameObject SourceObject; //Field offset: 0x20
		public int ToIndex; //Field offset: 0x28
		public ReorderableList ToList; //Field offset: 0x30

		public void Cancel() { }

	}

	[NullableContext(0)]
	internal class ReorderableListHandler : UnityEvent<ReorderableListEventStruct>
	{

		public ReorderableListHandler() { }

	}

	[Tooltip("Child container with re-orderable items in a layout group")]
	public LayoutGroup ContentLayout; //Field offset: 0x20
	[Tooltip("Parent area to draw the dragged element on top of containers. Defaults to the root Canvas")]
	public RectTransform DraggableArea; //Field offset: 0x28
	[Tooltip("Can items be dragged from the container?")]
	public bool IsDraggable; //Field offset: 0x30
	[Tooltip("Should the draggable components be removed or cloned?")]
	public bool CloneDraggedObject; //Field offset: 0x31
	[Tooltip("Can new draggable items be dropped in to the container?")]
	public bool IsDropable; //Field offset: 0x32
	[Tooltip("Should dropped items displace a current item if the list is full?\n Depending on the dropped items origin list, the displaced item may be added, dropped in space or deleted.")]
	public bool IsDisplacable; //Field offset: 0x33
	[Tooltip("Should items being dragged over this list have their sizes equalized?")]
	public bool EqualizeSizesOnDrag; //Field offset: 0x34
	public int maxItems; //Field offset: 0x38
	[Header("UI Re-orderable Events")]
	public ReorderableListHandler OnElementDropped; //Field offset: 0x40
	public ReorderableListHandler OnElementGrabbed; //Field offset: 0x48
	public ReorderableListHandler OnElementRemoved; //Field offset: 0x50
	public ReorderableListHandler OnElementAdded; //Field offset: 0x58
	public ReorderableListHandler OnElementDisplacedFrom; //Field offset: 0x60
	public ReorderableListHandler OnElementDisplacedTo; //Field offset: 0x68
	public ReorderableListHandler OnElementDisplacedFromReturned; //Field offset: 0x70
	public ReorderableListHandler OnElementDisplacedToReturned; //Field offset: 0x78
	public ReorderableListHandler OnElementDroppedWithMaxItems; //Field offset: 0x80
	private RectTransform _content; //Field offset: 0x88
	private ReorderableListContent _listContent; //Field offset: 0x90

	public RectTransform Content
	{
		 get { } //Length: 176
	}

	public ReorderableList() { }

	public RectTransform get_Content() { }

	private Canvas GetCanvas() { }

	public void Refresh() { }

	private void Start() { }

	public void TestReOrderableListTarget(ReorderableListEventStruct item) { }

}

