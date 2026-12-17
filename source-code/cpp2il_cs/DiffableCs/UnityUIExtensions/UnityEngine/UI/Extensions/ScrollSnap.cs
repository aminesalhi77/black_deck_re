namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Scroll Snap")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class ScrollSnap : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IScrollSnap
{
	[NullableContext(0)]
	internal sealed class PageSnapChange : MulticastDelegate
	{

		public PageSnapChange(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int page, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int page) { }

	}

	[NullableContext(0)]
	internal enum ScrollDirection
	{
		Horizontal = 0,
		Vertical = 1,
	}

	private ScrollRect _scroll_rect; //Field offset: 0x20
	private RectTransform _scrollRectTransform; //Field offset: 0x28
	private Transform _listContainerTransform; //Field offset: 0x30
	private int _pages; //Field offset: 0x38
	private int _startingPage; //Field offset: 0x3C
	private Vector3[] _pageAnchorPositions; //Field offset: 0x40
	private Vector3 _lerpTarget; //Field offset: 0x48
	private bool _lerp; //Field offset: 0x54
	private float _listContainerMinPosition; //Field offset: 0x58
	private float _listContainerMaxPosition; //Field offset: 0x5C
	private float _listContainerSize; //Field offset: 0x60
	private RectTransform _listContainerRectTransform; //Field offset: 0x68
	private Vector2 _listContainerCachedSize; //Field offset: 0x70
	private float _itemSize; //Field offset: 0x78
	private int _itemsCount; //Field offset: 0x7C
	private bool _startDrag; //Field offset: 0x80
	private Vector3 _positionOnDragStart; //Field offset: 0x84
	private int _pageOnDragStart; //Field offset: 0x90
	private bool _fastSwipeTimer; //Field offset: 0x94
	private int _fastSwipeCounter; //Field offset: 0x98
	private int _fastSwipeTarget; //Field offset: 0x9C
	[Tooltip("Button to go to the next page. (optional)")]
	public Button NextButton; //Field offset: 0xA0
	[Tooltip("Button to go to the previous page. (optional)")]
	public Button PrevButton; //Field offset: 0xA8
	[Range(1, 100)]
	[Tooltip("Number of items visible in one page of scroll frame.")]
	public int ItemsVisibleAtOnce; //Field offset: 0xB0
	[Tooltip("Sets minimum width of list items to 1/itemsVisibleAtOnce.")]
	public bool AutoLayoutItems; //Field offset: 0xB4
	[Tooltip("If you wish to update scrollbar numberOfSteps to number of active children on list.")]
	public bool LinkScrolbarSteps; //Field offset: 0xB5
	[Tooltip("If you wish to update scrollrect sensitivity to size of list element.")]
	public bool LinkScrolrectScrollSensitivity; //Field offset: 0xB6
	public bool UseFastSwipe; //Field offset: 0xB7
	public int FastSwipeThreshold; //Field offset: 0xB8
	[CompilerGenerated]
	private PageSnapChange onPageChange; //Field offset: 0xC0
	public ScrollDirection direction; //Field offset: 0xC8
	private bool fastSwipe; //Field offset: 0xCC

	public event PageSnapChange onPageChange
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public ScrollSnap() { }

	[CompilerGenerated]
	private void <Start>b__35_0() { }

	[CompilerGenerated]
	private void <Start>b__35_1() { }

	[CompilerGenerated]
	public void add_onPageChange(PageSnapChange value) { }

	public override void ChangePage(int page) { }

	public override int CurrentPage() { }

	private void LateUpdate() { }

	public void NextScreen() { }

	private void NextScreenCommand() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void PageChanged(int currentPage) { }

	public void PreviousScreen() { }

	private void PrevScreenCommand() { }

	[CompilerGenerated]
	public void remove_onPageChange(PageSnapChange value) { }

	public void ResetPage() { }

	public override void SetLerp(bool value) { }

	private void Start() { }

	public override void StartScreenChange() { }

	public void UpdateListItemPositions() { }

	public void UpdateListItemsSize() { }

	private void UpdateScrollbar(bool linkSteps) { }

}

