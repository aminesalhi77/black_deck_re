namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Vertical Scroller")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class UIVerticalScroller : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public int j; //Field offset: 0x10
		[Nullable(0)]
		public UIVerticalScroller <>4__this; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal void <updateChildren>b__0() { }

	}

	[NullableContext(0)]
	internal class IntEvent : UnityEvent<Int32>
	{

		public IntEvent() { }

	}

	[Tooltip("desired ScrollRect")]
	public ScrollRect scrollRect; //Field offset: 0x20
	[Tooltip("Center display area (position of zoomed content)")]
	public RectTransform center; //Field offset: 0x28
	[Tooltip("Size / spacing of elements")]
	public RectTransform elementSize; //Field offset: 0x30
	[Tooltip("Scale = 1/ (1+distance from center * shrinkage)")]
	public Vector2 elementShrinkage; //Field offset: 0x38
	[Tooltip("Minimum element scale (furthest from center)")]
	public Vector2 minScale; //Field offset: 0x40
	[Tooltip("Select the item to be in center on start.")]
	public int startingIndex; //Field offset: 0x48
	[Tooltip("Stop scrolling past last element from inertia.")]
	public bool stopMomentumOnEnd; //Field offset: 0x4C
	[Tooltip("Set Items out of center to not interactible.")]
	public bool disableUnfocused; //Field offset: 0x4D
	[Tooltip("Button to go to the next page. (optional)")]
	public GameObject scrollUpButton; //Field offset: 0x50
	[Tooltip("Button to go to the previous page. (optional)")]
	public GameObject scrollDownButton; //Field offset: 0x58
	[Tooltip("Event fired when a specific item is clicked, exposes index number of item. (optional)")]
	public IntEvent OnButtonClicked; //Field offset: 0x60
	[Tooltip("Event fired when the focused item is Changed. (optional)")]
	public IntEvent OnFocusChanged; //Field offset: 0x68
	[HideInInspector]
	public GameObject[] _arrayOfElements; //Field offset: 0x70
	[CompilerGenerated]
	private int <focusedElementIndex>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <result>k__BackingField; //Field offset: 0x80
	private Single[] distReposition; //Field offset: 0x88
	private Single[] distance; //Field offset: 0x90

	public private int focusedElementIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[HideInInspector]
	public RectTransform scrollingPanel
	{
		 get { } //Length: 28
	}

	public UIVerticalScroller(RectTransform center, RectTransform elementSize, ScrollRect scrollRect, GameObject[] arrayOfElements) { }

	public UIVerticalScroller() { }

	[CompilerGenerated]
	private void <Start>b__29_0() { }

	[CompilerGenerated]
	private void <Start>b__29_1() { }

	public void Awake() { }

	[CompilerGenerated]
	public int get_focusedElementIndex() { }

	[CompilerGenerated]
	public string get_result() { }

	public RectTransform get_scrollingPanel() { }

	public void ScrollDown() { }

	private void ScrollingElements() { }

	public void ScrollUp() { }

	[CompilerGenerated]
	private void set_focusedElementIndex(int value) { }

	[CompilerGenerated]
	private void set_result(string value) { }

	public void SnapToElement(int element) { }

	public void Start() { }

	public void Update() { }

	public void updateChildren(int startingIndex = -1, GameObject[] arrayOfElements = null) { }

}

