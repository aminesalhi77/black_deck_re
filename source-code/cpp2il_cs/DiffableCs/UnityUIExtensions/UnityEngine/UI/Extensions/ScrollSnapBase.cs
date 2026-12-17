namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class ScrollSnapBase : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollSnap, IPointerClickHandler
{
	[NullableContext(0)]
	internal class SelectionChangeEndEvent : UnityEvent<Int32>
	{

		public SelectionChangeEndEvent() { }

	}

	[NullableContext(0)]
	internal class SelectionChangeStartEvent : UnityEvent
	{

		public SelectionChangeStartEvent() { }

	}

	[NullableContext(0)]
	internal class SelectionPageChangedEvent : UnityEvent<Int32>
	{

		public SelectionPageChangedEvent() { }

	}

	internal Rect panelDimensions; //Field offset: 0x20
	internal RectTransform _screensContainer; //Field offset: 0x30
	internal bool _isVertical; //Field offset: 0x38
	internal int _screens; //Field offset: 0x3C
	internal float _scrollStartPosition; //Field offset: 0x40
	internal float _childSize; //Field offset: 0x44
	private float _childPos; //Field offset: 0x48
	private float _maskSize; //Field offset: 0x4C
	internal Vector2 _childAnchorPoint; //Field offset: 0x50
	internal ScrollRect _scroll_rect; //Field offset: 0x58
	internal Vector3 _lerp_target; //Field offset: 0x60
	internal bool _lerp; //Field offset: 0x6C
	internal bool _pointerDown; //Field offset: 0x6D
	internal bool _settled; //Field offset: 0x6E
	internal Vector3 _startPosition; //Field offset: 0x70
	[Tooltip("The currently active page")]
	internal int _currentPage; //Field offset: 0x7C
	internal int _previousPage; //Field offset: 0x80
	internal int _halfNoVisibleItems; //Field offset: 0x84
	internal bool _isInfinite; //Field offset: 0x88
	internal int _infiniteWindow; //Field offset: 0x8C
	internal float _infiniteOffset; //Field offset: 0x90
	private int _bottomItem; //Field offset: 0x94
	private int _topItem; //Field offset: 0x98
	internal bool _startEventCalled; //Field offset: 0x9C
	internal bool _endEventCalled; //Field offset: 0x9D
	internal bool _suspendEvents; //Field offset: 0x9E
	[SerializeField]
	[Tooltip("The screen / page to start the control on\n*Note, this is a 0 indexed array")]
	public int StartingScreen; //Field offset: 0xA0
	[Range(0, 8)]
	[SerializeField]
	[Tooltip("The distance between two pages based on page height, by default pages are next to each other")]
	public float PageStep; //Field offset: 0xA4
	[Tooltip("The gameobject that contains toggles which suggest pagination. (optional)")]
	public GameObject Pagination; //Field offset: 0xA8
	[Tooltip("Button to go to the previous page. (optional)")]
	public GameObject PrevButton; //Field offset: 0xB0
	[Tooltip("Button to go to the next page. (optional)")]
	public GameObject NextButton; //Field offset: 0xB8
	[Tooltip("Transition speed between pages. (optional)")]
	public float transitionSpeed; //Field offset: 0xC0
	[Tooltip("Hard Swipe forces to swiping to the next / previous page (optional)")]
	public bool UseHardSwipe; //Field offset: 0xC4
	[Tooltip("Fast Swipe makes swiping page next / previous (optional)")]
	public bool UseFastSwipe; //Field offset: 0xC5
	[Tooltip("Swipe Delta Threshold looks at the speed of input to decide if a swipe will be initiated (optional)")]
	public bool UseSwipeDeltaThreshold; //Field offset: 0xC6
	[Tooltip("Offset for how far a swipe has to travel to initiate a page change (optional)")]
	public int FastSwipeThreshold; //Field offset: 0xC8
	[Tooltip("Speed at which the ScrollRect will keep scrolling before slowing down and stopping (optional)")]
	public int SwipeVelocityThreshold; //Field offset: 0xCC
	[Tooltip("Threshold for swipe speed to initiate a swipe, below threshold will return to closest page (optional)")]
	public float SwipeDeltaThreshold; //Field offset: 0xD0
	[Tooltip("Use time scale instead of unscaled time (optional)")]
	public bool UseTimeScale; //Field offset: 0xD4
	[Tooltip("The visible bounds area, controls which items are visible/enabled. *Note Should use a RectMask. (optional)")]
	public RectTransform MaskArea; //Field offset: 0xD8
	[Tooltip("Pixel size to buffer around Mask Area. (optional)")]
	public float MaskBuffer; //Field offset: 0xE0
	[Tooltip("By default the container will lerp to the start when enabled in the scene, this option overrides this and forces it to simply jump without lerping")]
	public bool JumpOnEnable; //Field offset: 0xE4
	[Tooltip("By default the container will return to the original starting page when enabled, this option overrides this behaviour and stays on the current selection")]
	public bool RestartOnEnable; //Field offset: 0xE5
	[Tooltip("(Experimental)\nBy default, child array objects will use the parent transform\nHowever you can disable this for some interesting effects")]
	public bool UseParentTransform; //Field offset: 0xE6
	[Tooltip("Scroll Snap children. (optional)\nEither place objects in the scene as children OR\nPrefabs in this array, NOT BOTH")]
	public GameObject[] ChildObjects; //Field offset: 0xE8
	[SerializeField]
	[Tooltip("Event fires when a user starts to change the selection")]
	private SelectionChangeStartEvent m_OnSelectionChangeStartEvent; //Field offset: 0xF0
	[SerializeField]
	[Tooltip("Event fires as the page changes, while dragging or jumping")]
	private SelectionPageChangedEvent m_OnSelectionPageChangedEvent; //Field offset: 0xF8
	[SerializeField]
	[Tooltip("Event fires when the page settles after a user has dragged")]
	private SelectionChangeEndEvent m_OnSelectionChangeEndEvent; //Field offset: 0x100

	public internal int CurrentPage
	{
		 get { } //Length: 8
		internal set { } //Length: 488
	}

	public SelectionChangeEndEvent OnSelectionChangeEndEvent
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public SelectionChangeStartEvent OnSelectionChangeStartEvent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SelectionPageChangedEvent OnSelectionPageChangedEvent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool PointerDown
	{
		 get { } //Length: 8
	}

	public ScrollSnapBase() { }

	[CompilerGenerated]
	private void <Awake>b__65_0() { }

	[CompilerGenerated]
	private void <Awake>b__65_1() { }

	private void Awake() { }

	private void ChangeBulletsInfo(int targetScreen) { }

	public override void ChangePage(int page) { }

	public void CurrentPageObject(out Transform returnObject) { }

	public Transform CurrentPageObject() { }

	internal void EndScreenChange() { }

	public int get_CurrentPage() { }

	public SelectionChangeEndEvent get_OnSelectionChangeEndEvent() { }

	public SelectionChangeStartEvent get_OnSelectionChangeStartEvent() { }

	public SelectionPageChangedEvent get_OnSelectionPageChangedEvent() { }

	public bool get_PointerDown() { }

	internal int GetPageforPosition(Vector3 pos) { }

	internal void GetPositionforPage(int page, ref Vector3 target) { }

	public void GoToScreen(int screenIndex, bool pagination = false) { }

	internal void InitialiseChildObjects() { }

	internal void InitialiseChildObjectsFromArray() { }

	internal void InitialiseChildObjectsFromScene() { }

	internal bool IsRectSettledOnaPage(Vector3 pos) { }

	public void NextScreen() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	internal void OnCurrentScreenChange(int currentScreen) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	private void OnValidate() { }

	public void PreviousScreen() { }

	internal void ScreenChange() { }

	internal void ScrollToClosestElement() { }

	internal void set_CurrentPage(int value) { }

	public void set_OnSelectionChangeEndEvent(SelectionChangeEndEvent value) { }

	public void set_OnSelectionChangeStartEvent(SelectionChangeStartEvent value) { }

	public void set_OnSelectionPageChangedEvent(SelectionPageChangedEvent value) { }

	public override void SetLerp(bool value) { }

	public override void StartScreenChange() { }

	private void ToggleNavigationButtons(int targetScreen) { }

	private override int UnityEngine.UI.Extensions.IScrollSnap.CurrentPage() { }

	internal void UpdateVisible() { }

}

