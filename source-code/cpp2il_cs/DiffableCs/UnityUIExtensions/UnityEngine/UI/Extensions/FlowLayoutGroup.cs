namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Flow Layout Group")]
[Nullable(0)]
[NullableContext(1)]
public class FlowLayoutGroup : LayoutGroup
{
	[NullableContext(0)]
	internal enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	public float SpacingX; //Field offset: 0x60
	public float SpacingY; //Field offset: 0x64
	public bool ExpandHorizontalSpacing; //Field offset: 0x68
	public bool ChildForceExpandWidth; //Field offset: 0x69
	public bool ChildForceExpandHeight; //Field offset: 0x6A
	public bool invertOrder; //Field offset: 0x6B
	private float _layoutHeight; //Field offset: 0x6C
	private float _layoutWidth; //Field offset: 0x70
	[SerializeField]
	protected Axis m_StartAxis; //Field offset: 0x74
	private readonly IList<RectTransform> _itemList; //Field offset: 0x78

	protected bool IsCenterAlign
	{
		 get { } //Length: 40
	}

	protected bool IsLowerAlign
	{
		 get { } //Length: 20
	}

	protected bool IsMiddleAlign
	{
		 get { } //Length: 20
	}

	protected bool IsRightAlign
	{
		 get { } //Length: 40
	}

	public Axis startAxis
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public FlowLayoutGroup() { }

	private float CalculateColHorizontalOffset(float groupWidth, float xOffset, float currentColWidth) { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private float CalculateRowVerticalOffset(float groupHeight, float yOffset, float currentRowHeight) { }

	protected bool get_IsCenterAlign() { }

	protected bool get_IsLowerAlign() { }

	protected bool get_IsMiddleAlign() { }

	protected bool get_IsRightAlign() { }

	public Axis get_startAxis() { }

	public float GetGreatestMinimumChildHeigth() { }

	public float GetGreatestMinimumChildWidth() { }

	protected void LayoutCol(IList<RectTransform> contents, float colWidth, float colHeight, float maxHeight, float xOffset, float yOffset, int axis) { }

	protected void LayoutRow(IList<RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis) { }

	public void set_startAxis(Axis value) { }

	public float SetLayout(int axis, bool layoutInput) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

