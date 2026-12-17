namespace SRF.UI.Layout;

[AddComponentMenu("SRF/UI/Layout/Flow Layout Group")]
[Nullable(0)]
[NullableContext(1)]
public class FlowLayoutGroup : LayoutGroup
{
	private readonly IList<RectTransform> _rowList; //Field offset: 0x60
	private float _layoutHeight; //Field offset: 0x68
	public bool ChildForceExpandHeight; //Field offset: 0x6C
	public bool ChildForceExpandWidth; //Field offset: 0x6D
	public float Spacing; //Field offset: 0x70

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

	public FlowLayoutGroup() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private float CalculateRowVerticalOffset(float groupHeight, float yOffset, float currentRowHeight) { }

	protected bool get_IsCenterAlign() { }

	protected bool get_IsLowerAlign() { }

	protected bool get_IsMiddleAlign() { }

	protected bool get_IsRightAlign() { }

	public float GetGreatestMinimumChildWidth() { }

	protected void LayoutRow(IList<RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis) { }

	public float SetLayout(float width, int axis, bool layoutInput) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

