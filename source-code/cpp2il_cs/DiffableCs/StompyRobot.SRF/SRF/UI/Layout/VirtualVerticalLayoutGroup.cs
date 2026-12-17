namespace SRF.UI.Layout;

[AddComponentMenu("SRF/UI/Layout/VerticalLayoutGroup (Virtualizing)")]
[Nullable(0)]
[NullableContext(1)]
public class VirtualVerticalLayoutGroup : LayoutGroup, IPointerClickHandler, IEventSystemHandler
{
	[Nullable(0)]
	private class Row
	{
		public object Data; //Field offset: 0x10
		public int Index; //Field offset: 0x18
		public RectTransform Rect; //Field offset: 0x20
		public StyleRoot Root; //Field offset: 0x28
		public IVirtualView View; //Field offset: 0x30

		public Row() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal class SelectedItemChangedEvent : UnityEvent<Object>
	{

		public SelectedItemChangedEvent() { }

	}

	private readonly SRList<Object> _itemList; //Field offset: 0x60
	private readonly SRList<Int32> _visibleItemList; //Field offset: 0x68
	private bool _isDirty; //Field offset: 0x70
	private SRList<Row> _rowCache; //Field offset: 0x78
	private ScrollRect _scrollRect; //Field offset: 0x80
	private int _selectedIndex; //Field offset: 0x88
	private object _selectedItem; //Field offset: 0x90
	[SerializeField]
	private SelectedItemChangedEvent _selectedItemChanged; //Field offset: 0x98
	private int _visibleItemCount; //Field offset: 0xA0
	private SRList<Row> _visibleRows; //Field offset: 0xA8
	public StyleSheet AltRowStyleSheet; //Field offset: 0xB0
	public bool EnableSelection; //Field offset: 0xB8
	public RectTransform ItemPrefab; //Field offset: 0xC0
	public int RowPadding; //Field offset: 0xC8
	public StyleSheet RowStyleSheet; //Field offset: 0xD0
	public StyleSheet SelectedRowStyleSheet; //Field offset: 0xD8
	public float Spacing; //Field offset: 0xE0
	public bool StickToBottom; //Field offset: 0xE4
	private float _itemHeight; //Field offset: 0xE8

	private bool AlignBottom
	{
		private get { } //Length: 20
	}

	private bool AlignTop
	{
		private get { } //Length: 16
	}

	private float ItemHeight
	{
		private get { } //Length: 408
	}

	public virtual float minHeight
	{
		 get { } //Length: 184
	}

	private ScrollRect ScrollRect
	{
		private get { } //Length: 168
	}

	public object SelectedItem
	{
		 get { } //Length: 8
		 set { } //Length: 372
	}

	public SelectedItemChangedEvent SelectedItemChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VirtualVerticalLayoutGroup() { }

	public void AddItem(object item) { }

	protected virtual void Awake() { }

	public virtual void CalculateLayoutInputVertical() { }

	public void ClearItems() { }

	private Row CreateRow() { }

	private bool get_AlignBottom() { }

	private bool get_AlignTop() { }

	private float get_ItemHeight() { }

	public virtual float get_minHeight() { }

	private ScrollRect get_ScrollRect() { }

	public object get_SelectedItem() { }

	public SelectedItemChangedEvent get_SelectedItemChanged() { }

	private Row GetRow(int forIndex) { }

	protected void InvalidateItem(int itemIndex) { }

	protected virtual void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	private void OnScrollRectValueChanged(Vector2 d) { }

	private void PopulateRow(int index, Row row) { }

	private void RecycleRow(Row row) { }

	protected void RefreshIndexCache() { }

	public void RemoveItem(object item) { }

	protected void ScrollUpdate() { }

	public void set_SelectedItem(object value) { }

	public void set_SelectedItemChanged(SelectedItemChangedEvent value) { }

	private void SetDirty() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

	protected virtual void Start() { }

	protected void Update() { }

}

