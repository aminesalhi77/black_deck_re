namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ContentSnapScrollHorizontal")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class ContentScrollSnapHorizontal : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
{
	[CompilerGenerated]
	private sealed class <LerpToContent>d__71 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ContentScrollSnapHorizontal <>4__this; //Field offset: 0x20
		private Vector3 <originalContentPos>5__2; //Field offset: 0x28
		private float <elapsedTime>5__3; //Field offset: 0x34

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
		public <LerpToContent>d__71(int <>1__state) { }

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
	private sealed class <SlideAndLerp>d__70 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ContentScrollSnapHorizontal <>4__this; //Field offset: 0x20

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
		public <SlideAndLerp>d__70(int <>1__state) { }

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

	[NullableContext(0)]
	internal class CurrentItemChangeEvent : UnityEvent<Int32>
	{

		public CurrentItemChangeEvent() { }

	}

	[NullableContext(0)]
	internal class FoundItemToSnapToEvent : UnityEvent<Int32>
	{

		public FoundItemToSnapToEvent() { }

	}

	[NullableContext(0)]
	internal struct MoveInfo
	{
		internal enum IndexType
		{
			childIndex = 0,
			positionIndex = 1,
		}

		[Tooltip("Child Index means the Index corresponds to the content item at that index in the hierarchy.\nPosition Index means the Index corresponds to the content item in that snap position.\nA higher Position Index in a Horizontal Scroll Snap means it would be further to the right.")]
		public IndexType indexType; //Field offset: 0x0
		[Tooltip("Zero based")]
		public int index; //Field offset: 0x4
		[Tooltip("If this is true the snap scroll will jump to the index, otherwise it will lerp there.")]
		public bool jump; //Field offset: 0x8
		[Tooltip("If jump is false this is the time it will take to lerp to the index")]
		public float duration; //Field offset: 0xC

		public MoveInfo(IndexType _indexType, int _index) { }

		public MoveInfo(IndexType _indexType, int _index, bool _jump, float _duration) { }

	}

	[NullableContext(0)]
	internal class SnappedToItemEvent : UnityEvent<Int32>
	{

		public SnappedToItemEvent() { }

	}

	[NullableContext(0)]
	internal class StartMovementEvent : UnityEvent
	{

		public StartMovementEvent() { }

	}

	public bool ignoreInactiveItems; //Field offset: 0x20
	public MoveInfo startInfo; //Field offset: 0x24
	public GameObject prevButton; //Field offset: 0x38
	public GameObject nextButton; //Field offset: 0x40
	public GameObject pagination; //Field offset: 0x48
	[Tooltip("The velocity below which the scroll rect will start to snap")]
	public int snappingVelocityThreshold; //Field offset: 0x50
	[Header("Paging Info")]
	[Tooltip("Should the pagination & buttons jump or lerp to the items")]
	public bool jumpToItem; //Field offset: 0x54
	[Tooltip("The time it will take for the pagination or buttons to move between items")]
	public float lerpTime; //Field offset: 0x58
	[Header("Events")]
	[SerializeField]
	[Tooltip("Event is triggered whenever the scroll rect starts to move, even when triggered programmatically")]
	private StartMovementEvent m_StartMovementEvent; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Event is triggered whenever the closest item to the center of the scrollrect changes")]
	private CurrentItemChangeEvent m_CurrentItemChangeEvent; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Event is triggered when the ContentSnapScroll decides which item it is going to snap to. Returns the index of the closest position.")]
	private FoundItemToSnapToEvent m_FoundItemToSnapToEvent; //Field offset: 0x70
	[SerializeField]
	[Tooltip("Event is triggered when we finally settle on an element. Returns the index of the item's position.")]
	private SnappedToItemEvent m_SnappedToItemEvent; //Field offset: 0x78
	private ScrollRect scrollRect; //Field offset: 0x80
	private RectTransform scrollRectTransform; //Field offset: 0x88
	private RectTransform contentTransform; //Field offset: 0x90
	private List<Vector3> contentPositions; //Field offset: 0x98
	private Vector3 lerpTarget; //Field offset: 0xA0
	private float totalScrollableWidth; //Field offset: 0xAC
	private DrivenRectTransformTracker tracker; //Field offset: 0xB0
	private float mLerpTime; //Field offset: 0xB4
	private int _closestItem; //Field offset: 0xB8
	private bool mSliding; //Field offset: 0xBC
	private bool mLerping; //Field offset: 0xBD

	public int ClosestItemIndex
	{
		 get { } //Length: 108
	}

	private bool ContentIsHorizonalLayoutGroup
	{
		private get { } //Length: 140
	}

	public CurrentItemChangeEvent CurrentItemChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool IsScrollRectAvailable
	{
		private get { } //Length: 176
	}

	public FoundItemToSnapToEvent ItemFoundToSnap
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SnappedToItemEvent ItemSnappedTo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Lerping
	{
		 get { } //Length: 8
	}

	public int LerpTargetIndex
	{
		 get { } //Length: 88
	}

	public StartMovementEvent MovementStarted
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Moving
	{
		 get { } //Length: 32
	}

	public bool Sliding
	{
		 get { } //Length: 8
	}

	public ContentScrollSnapHorizontal() { }

	[CompilerGenerated]
	private void <Awake>b__51_0() { }

	[CompilerGenerated]
	private void <Awake>b__51_1() { }

	private void Awake() { }

	private void ChangePaginationInfo(int targetScreen) { }

	private Vector2 DstFromTopLeftOfTransformToTopLeftOfParent(RectTransform rt) { }

	private Vector3 FindClosestFrom(Vector3 start) { }

	public int get_ClosestItemIndex() { }

	private bool get_ContentIsHorizonalLayoutGroup() { }

	public CurrentItemChangeEvent get_CurrentItemChanged() { }

	private bool get_IsScrollRectAvailable() { }

	public FoundItemToSnapToEvent get_ItemFoundToSnap() { }

	public SnappedToItemEvent get_ItemSnappedTo() { }

	public bool get_Lerping() { }

	public int get_LerpTargetIndex() { }

	public StartMovementEvent get_MovementStarted() { }

	public bool get_Moving() { }

	public bool get_Sliding() { }

	public void GoTo(MoveInfo info) { }

	private void GoToChild(int index, bool jump) { }

	private void GoToContentPos(int index, bool jump) { }

	[IteratorStateMachine(typeof(<LerpToContent>d__71))]
	private IEnumerator LerpToContent() { }

	public void NextItem() { }

	public override void OnBeginDrag(PointerEventData ped) { }

	private void OnDisable() { }

	public override void OnEndDrag(PointerEventData ped) { }

	public void PreviousItem() { }

	public void set_CurrentItemChanged(CurrentItemChangeEvent value) { }

	public void set_ItemFoundToSnap(FoundItemToSnapToEvent value) { }

	public void set_ItemSnappedTo(SnappedToItemEvent value) { }

	public void set_MovementStarted(StartMovementEvent value) { }

	public void SetNewItems(ref List<Transform>& newItems) { }

	private void SetupDrivenTransforms() { }

	private void SetupSnapScroll() { }

	private void SetupWithCalculatedSpacing() { }

	private void SetupWithHorizontalLayoutGroup() { }

	[IteratorStateMachine(typeof(<SlideAndLerp>d__70))]
	private IEnumerator SlideAndLerp() { }

	private void StopMovement() { }

	private void Update() { }

	public void UpdateLayout() { }

	public void UpdateLayoutAndMoveTo(MoveInfo info) { }

}

