namespace SRDebugger.UI.Controls;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
public class ProfilerGraphControl : Graphic
{
	[NullableContext(0)]
	internal enum VerticalAlignments
	{
		Top = 0,
		Bottom = 1,
	}

	public const float DataPointWidth = 4; //Field offset: 0x0
	private static readonly Single[] ScaleSteps; //Field offset: 0x0
	public const int LineCount = 3; //Field offset: 0x0
	public const float DataPointVerticalMargin = 2; //Field offset: 0x0
	public const float DataPointMargin = 2; //Field offset: 0x0
	public VerticalAlignments VerticalAlignment; //Field offset: 0xA4
	public bool FloatingScale; //Field offset: 0xA8
	public bool TargetFpsUseApplication; //Field offset: 0xA9
	public bool DrawAxes; //Field offset: 0xAA
	public int TargetFps; //Field offset: 0xAC
	public bool Clip; //Field offset: 0xB0
	public int VerticalPadding; //Field offset: 0xB4
	public Color[] LineColours; //Field offset: 0xB8
	private IProfilerService _profilerService; //Field offset: 0xC0
	private ProfilerGraphAxisLabel[] _axisLabels; //Field offset: 0xC8
	private Rect _clipBounds; //Field offset: 0xD0
	private readonly List<Vector3> _meshVertices; //Field offset: 0xE0
	private readonly List<Color32> _meshVertexColors; //Field offset: 0xE8
	private readonly List<Int32> _meshTriangles; //Field offset: 0xF0

	private static ProfilerGraphControl() { }

	public ProfilerGraphControl() { }

	protected void AddRect(Vector3 tl, Vector3 tr, Vector3 bl, Vector3 br, Color c) { }

	protected virtual void Awake() { }

	protected float CalculateMaxFrameTime() { }

	protected int CalculateVisibleDataPointCount() { }

	protected void DrawAxis(float frameTime, float yPosition, ProfilerGraphAxisLabel label) { }

	protected void DrawDataPoint(float xPosition, float verticalScale, ProfilerFrame frame) { }

	private ProfilerGraphAxisLabel GetAxisLabel(int index) { }

	protected ProfilerFrame GetFrame(int i) { }

	protected int GetFrameBufferCurrentSize() { }

	protected int GetFrameBufferMaxSize() { }

	[Obsolete]
	protected virtual void OnPopulateMesh(Mesh m) { }

	protected virtual void Start() { }

	protected void Update() { }

}

