namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class DynamicGrid : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TView, TController> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DynamicElement`2<TView, TController>, Boolean> <>9__83_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateView>b__83_0(DynamicElement<TView, TController> element) { }

	}

	[SerializeField]
	protected RectTransform viewportTransform; //Field offset: 0x0
	private DynamicElement<TView, TController> _element; //Field offset: 0x0
	private int _index; //Field offset: 0x0
	private int _skipIndex; //Field offset: 0x0
	private int _column; //Field offset: 0x0
	private int _line; //Field offset: 0x0
	private int _lineSpacing; //Field offset: 0x0
	private int _categoryCount; //Field offset: 0x0
	private int _oldColumn; //Field offset: 0x0
	private int _oldLine; //Field offset: 0x0
	private int _oldLineSpacing; //Field offset: 0x0
	private bool _isSecondPass; //Field offset: 0x0
	private Vector2 _startPosition; //Field offset: 0x0
	private Vector2 _position; //Field offset: 0x0
	private Rect _elementRect; //Field offset: 0x0
	private bool _isVisible; //Field offset: 0x0
	private bool _isVisibleLast; //Field offset: 0x0
	private bool _isView; //Field offset: 0x0
	private Vector2 _delta; //Field offset: 0x0
	private TView _view; //Field offset: 0x0
	private Vector2 _currentCellSize; //Field offset: 0x0
	private Vector2 _currentCellSizeTransform; //Field offset: 0x0
	private Vector2 _oldCurrentCellSize; //Field offset: 0x0
	private Vector2 _calculatePosition; //Field offset: 0x0
	private bool _isFirstPass; //Field offset: 0x0
	private Rect _selfRect; //Field offset: 0x0
	private Rect _viewportRect; //Field offset: 0x0
	[SerializeField]
	protected bool isCustomPosition; //Field offset: 0x0
	[SerializeField]
	protected bool isCustomCellSize; //Field offset: 0x0
	[SerializeField]
	protected RectOffset padding; //Field offset: 0x0
	[SerializeField]
	protected Vector2 cellSize; //Field offset: 0x0
	[SerializeField]
	protected Vector2 spacing; //Field offset: 0x0
	[SerializeField]
	protected int columnCount; //Field offset: 0x0
	[SerializeField]
	protected bool isHorizontal; //Field offset: 0x0
	[SerializeField]
	protected bool isUseCategory; //Field offset: 0x0
	[SerializeField]
	protected RectOffset categoryPadding; //Field offset: 0x0
	[SerializeField]
	protected Vector2 categorySpacing; //Field offset: 0x0
	[SerializeField]
	protected int startSortIndex; //Field offset: 0x0
	private bool _isShow; //Field offset: 0x0
	private bool _isInitRectTransform; //Field offset: 0x0
	private RectTransform _rectTransform; //Field offset: 0x0
	private int _maxVisibleCount; //Field offset: 0x0
	private int _minElementsCount; //Field offset: 0x0
	private readonly List<DynamicElement`2<TView, TController>> _elements; //Field offset: 0x0
	private readonly HashSet<TView> _views; //Field offset: 0x0
	private readonly Queue<TView> _poolViews; //Field offset: 0x0
	private readonly Queue<DynamicElement`2<TView, TController>> _removeElements; //Field offset: 0x0
	private readonly Queue<DynamicElement`2<TView, TController>> _addElements; //Field offset: 0x0
	private readonly Vector3[] _viewportCorners; //Field offset: 0x0
	private readonly Vector3[] _selfCorners; //Field offset: 0x0
	private float _verticalSize; //Field offset: 0x0
	private IEnumerable<TController> _controllers; //Field offset: 0x0

	public Vector2 CellSize
	{
		 get { } //Length: 8
	}

	public int ColumnCount
	{
		 get { } //Length: 8
	}

	public IEnumerable<TController> Controllers
	{
		 get { } //Length: 8
	}

	protected Vector2 CurrentCellSize
	{
		 set { } //Length: 12
	}

	protected abstract string ElementPoolTag
	{
		 get { } //Length: 0
	}

	public List<DynamicElement`2<TView, TController>> Elements
	{
		 get { } //Length: 8
	}

	public RectOffset Padding
	{
		 get { } //Length: 8
	}

	public Vector2 Spacing
	{
		 get { } //Length: 8
	}

	public HashSet<TView> Views
	{
		 get { } //Length: 8
	}

	protected DynamicGrid`2() { }

	public void AddCategory(IEnumerable<TController> controllers, string category, int emptyElementsCount = 0) { }

	protected abstract DynamicElement<TView, TController> CreateDynamicElement() { }

	public void ForceViewportUpdate() { }

	public void FullRefresh() { }

	public Vector2 get_CellSize() { }

	public int get_ColumnCount() { }

	public IEnumerable<TController> get_Controllers() { }

	protected abstract string get_ElementPoolTag() { }

	public List<DynamicElement`2<TView, TController>> get_Elements() { }

	public RectOffset get_Padding() { }

	public Vector2 get_Spacing() { }

	public HashSet<TView> get_Views() { }

	private TView GetView(bool forceCreate = false) { }

	private void LateUpdate() { }

	public virtual void OnCreate() { }

	public void Refresh(IEnumerable<TController> controllers = null, int maxVisibleCount = -1, int minElementsCount = -1) { }

	public virtual void ResetElement() { }

	protected void set_CurrentCellSize(Vector2 value) { }

	private void SetCurrentCellSize(DynamicElement<TView, TController> element) { }

	public void SetPadding(RectOffset padding) { }

	public void SetSpacing(ref Vector2 spacing) { }

	public override void Setup(IEnumerable<TController> controllers, int maxVisibleCount, int minElementsCount = -1) { }

	public void SetViewport(RectTransform viewportTransform) { }

	private void UpdateHorizontalSize() { }

	public void UpdateSize() { }

	private void UpdateVerticalSize() { }

	private void UpdateView() { }

}

