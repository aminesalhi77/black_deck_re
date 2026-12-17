namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineRendererList")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class UILineRendererList : UIPrimitiveBase
{
	[NullableContext(0)]
	internal enum BezierType
	{
		None = 0,
		Quick = 1,
		Basic = 2,
		Improved = 3,
		Catenary = 4,
	}

	[NullableContext(0)]
	internal enum JoinType
	{
		Bevel = 0,
		Miter = 1,
	}

	[NullableContext(0)]
	private enum SegmentType
	{
		Start = 0,
		Middle = 1,
		End = 2,
		Full = 3,
	}

	private const float MIN_MITER_JOIN = 0.2617994; //Field offset: 0x0
	private const float MIN_BEVEL_NICE_JOIN = 0.5235988; //Field offset: 0x0
	private static Vector2 UV_TOP_LEFT; //Field offset: 0x0
	private static Vector2 UV_BOTTOM_LEFT; //Field offset: 0x8
	private static Vector2 UV_TOP_CENTER_LEFT; //Field offset: 0x10
	private static Vector2 UV_TOP_CENTER_RIGHT; //Field offset: 0x18
	private static Vector2 UV_BOTTOM_CENTER_LEFT; //Field offset: 0x20
	private static Vector2 UV_BOTTOM_CENTER_RIGHT; //Field offset: 0x28
	private static Vector2 UV_TOP_RIGHT; //Field offset: 0x30
	private static Vector2 UV_BOTTOM_RIGHT; //Field offset: 0x38
	private static Vector2[] startUvs; //Field offset: 0x40
	private static Vector2[] middleUvs; //Field offset: 0x48
	private static Vector2[] endUvs; //Field offset: 0x50
	private static Vector2[] fullUvs; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Points to draw lines between\n Can be improved using the Resolution Option")]
	internal List<Vector2> m_points; //Field offset: 0x100
	[SerializeField]
	[Tooltip("Thickness of the line")]
	internal float lineThickness; //Field offset: 0x108
	[SerializeField]
	[Tooltip("Use the relative bounds of the Rect Transform (0,0 -> 0,1) or screen space coordinates")]
	internal bool relativeSize; //Field offset: 0x10C
	[SerializeField]
	[Tooltip("Do the points identify a single line or split pairs of lines")]
	internal bool lineList; //Field offset: 0x10D
	[SerializeField]
	[Tooltip("Add end caps to each line\nMultiple caps when used with Line List")]
	internal bool lineCaps; //Field offset: 0x10E
	[SerializeField]
	[Tooltip("Resolution of the Bezier curve, different to line Resolution")]
	internal int bezierSegmentsPerCurve; //Field offset: 0x110
	[Tooltip("The type of Join used between lines, Square/Mitre or Curved/Bevel")]
	public JoinType LineJoins; //Field offset: 0x114
	[Tooltip("Bezier method to apply to line, see docs for options\nCan't be used in conjunction with Resolution as Bezier already changes the resolution")]
	public BezierType BezierMode; //Field offset: 0x118
	[HideInInspector]
	public bool drivenExternally; //Field offset: 0x11C

	public int BezierSegmentsPerCurve
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool LineCaps
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool LineList
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float LineThickness
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public List<Vector2> Points
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public bool RelativeSize
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public UILineRendererList() { }

	public void AddPoint(Vector2 pointToAdd) { }

	public void ClearPoints() { }

	private UIVertex[] CreateLineCap(Vector2 start, Vector2 end, SegmentType type) { }

	private UIVertex[] CreateLineSegment(Vector2 start, Vector2 end, SegmentType type) { }

	protected virtual void GeneratedUVs() { }

	public int get_BezierSegmentsPerCurve() { }

	public bool get_LineCaps() { }

	public bool get_LineList() { }

	public float get_LineThickness() { }

	public List<Vector2> get_Points() { }

	public bool get_RelativeSize() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	private void PopulateMesh(VertexHelper vh, List<Vector2> pointsToDraw) { }

	public void RemovePoint(Vector2 pointToRemove) { }

	protected virtual void ResolutionToNativeSize(float distance) { }

	public void set_BezierSegmentsPerCurve(int value) { }

	public void set_LineCaps(bool value) { }

	public void set_LineList(bool value) { }

	public void set_LineThickness(float value) { }

	public void set_Points(List<Vector2> value) { }

	public void set_RelativeSize(bool value) { }

}

