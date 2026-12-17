using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class DynamicGrid<TView, TController> : BaseElement where TView : notnull, PoolElement where TController : notnull
{
	[SerializeField]
	protected RectTransform viewportTransform;

	[SerializeField]
	protected bool isCustomPosition;

	[SerializeField]
	protected bool isCustomCellSize;

	[SerializeField]
	protected RectOffset padding;

	[SerializeField]
	protected Vector2 cellSize;

	[SerializeField]
	protected Vector2 spacing;

	[SerializeField]
	protected int columnCount;

	[SerializeField]
	protected bool isHorizontal;

	[SerializeField]
	protected bool isUseCategory;

	[SerializeField]
	protected RectOffset categoryPadding;

	[SerializeField]
	protected Vector2 categorySpacing;

	[SerializeField]
	protected int startSortIndex;

	private bool _isShow;

	private bool _isInitRectTransform;

	private RectTransform _rectTransform;

	private int _maxVisibleCount;

	private int _minElementsCount;

	private readonly List<DynamicElement<TView, TController>> _elements;

	private readonly HashSet<TView> _views;

	private readonly Queue<TView> _poolViews;

	private readonly Queue<DynamicElement<TView, TController>> _removeElements;

	private readonly Queue<DynamicElement<TView, TController>> _addElements;

	private readonly Vector3[] _viewportCorners;

	private readonly Vector3[] _selfCorners;

	private Rect _viewportRect;

	private Rect _selfRect;

	private bool _isFirstPass;

	private bool _isSecondPass;

	private DynamicElement<TView, TController> _element;

	private int _index;

	private int _skipIndex;

	private int _column;

	private int _line;

	private int _lineSpacing;

	private int _categoryCount;

	private int _oldColumn;

	private int _oldLine;

	private int _oldLineSpacing;

	private Vector2 _startPosition;

	private Vector2 _calculatePosition;

	private Vector2 _position;

	private Rect _elementRect;

	private bool _isVisible;

	private bool _isVisibleLast;

	private bool _isView;

	private Vector2 _delta;

	private TView _view;

	private Vector2 _currentCellSize;

	private Vector2 _currentCellSizeTransform;

	private Vector2 _oldCurrentCellSize;

	private float _verticalSize;

	private IEnumerable<TController> _controllers;

	public HashSet<TView> Views => null;

	public List<DynamicElement<TView, TController>> Elements => null;

	public IEnumerable<TController> Controllers => null;

	public int ColumnCount => 0;

	public RectOffset Padding => null;

	public Vector2 Spacing => default;

	public Vector2 CellSize => default;

	protected abstract string ElementPoolTag { get; }

	protected Vector2 CurrentCellSize
	{
		set
		{
		}
	}

	protected abstract DynamicElement<TView, TController> CreateDynamicElement();

	public override void OnCreate()
	{
	}

	public void SetSpacing(ref Vector2 spacing)
	{
	}

	public void SetPadding(RectOffset padding)
	{
	}

	public void SetViewport(RectTransform viewportTransform)
	{
	}

	public virtual void Setup(IEnumerable<TController> controllers, int maxVisibleCount, int minElementsCount = -1)
	{
	}

	public override void ResetElement()
	{
	}

	public void AddCategory(IEnumerable<TController> controllers, string category, int emptyElementsCount = 0)
	{
	}

	public void UpdateSize()
	{
	}

	public void Refresh(IEnumerable<TController> controllers = null, int maxVisibleCount = -1, int minElementsCount = -1)
	{
	}

	public void FullRefresh()
	{
	}

	private void LateUpdate()
	{
	}

	public void ForceViewportUpdate()
	{
	}

	private void UpdateView()
	{
	}

	private TView GetView(bool forceCreate = false)
	{
		return null;
	}

	private void UpdateVerticalSize()
	{
	}

	private void UpdateHorizontalSize()
	{
	}

	private void SetCurrentCellSize(DynamicElement<TView, TController> element)
	{
	}
}
