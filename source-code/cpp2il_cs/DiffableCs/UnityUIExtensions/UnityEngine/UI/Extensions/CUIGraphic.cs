namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Curly UI Graphic")]
[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Graphic))]
[RequireComponent(typeof(RectTransform))]
public class CUIGraphic : BaseMeshEffect
{
	public static readonly int bottomCurveIdx; //Field offset: 0x0
	public static readonly int topCurveIdx; //Field offset: 0x4
	[SerializeField]
	[Tooltip("Set true to make the curve/morph to work. Set false to quickly see the original UI.")]
	protected bool isCurved; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Set true to dynamically change the curve according to the dynamic change of the UI layout")]
	protected bool isLockWithRatio; //Field offset: 0x29
	[Range(0.01, 30)]
	[SerializeField]
	[Tooltip("Pick a higher resolution to improve the quality of the curved graphic.")]
	protected float resolution; //Field offset: 0x2C
	protected RectTransform rectTrans; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Put in the Graphic you want to curve/morph here.")]
	protected Graphic uiGraphic; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Put in the reference Graphic that will be used to tune the bezier curves. Think button image and text.")]
	protected CUIGraphic refCUIGraphic; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Do not touch this unless you are sure what you are doing. The curves are (re)generated automatically.")]
	protected CUIBezierCurve[] refCurves; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	protected Vector3_Array2D[] refCurvesControlRatioPoints; //Field offset: 0x50
	protected List<UIVertex> reuse_quads; //Field offset: 0x58

	public bool IsCurved
	{
		 get { } //Length: 8
	}

	public bool IsLockWithRatio
	{
		 get { } //Length: 8
	}

	public RectTransform RectTrans
	{
		 get { } //Length: 8
	}

	public CUIGraphic RefCUIGraphic
	{
		 get { } //Length: 8
	}

	public CUIBezierCurve[] RefCurves
	{
		 get { } //Length: 8
	}

	public Vector3_Array2D[] RefCurvesControlRatioPoints
	{
		 get { } //Length: 8
	}

	public Graphic UIGraphic
	{
		 get { } //Length: 8
	}

	private static CUIGraphic() { }

	public CUIGraphic() { }

	protected virtual void Awake() { }

	public void FixTextToRectTrans() { }

	public bool get_IsCurved() { }

	public bool get_IsLockWithRatio() { }

	public RectTransform get_RectTrans() { }

	public CUIGraphic get_RefCUIGraphic() { }

	public CUIBezierCurve[] get_RefCurves() { }

	public Vector3_Array2D[] get_RefCurvesControlRatioPoints() { }

	public Graphic get_UIGraphic() { }

	public Vector3 GetBCurveSandwichSpacePoint(float _xTime, float _yTime) { }

	public Vector3 GetBCurveSandwichSpaceTangent(float _xTime, float _yTime) { }

	public virtual void ModifyMesh(VertexHelper _vh) { }

	public virtual void ModifyMesh(Mesh _mesh) { }

	protected override void modifyVertices(List<UIVertex> _verts) { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void ReferenceCUIForBCurves() { }

	public void Refresh() { }

	public override void ReportSet() { }

	protected void solveDoubleEquationWithVector(float _x_1, float _y_1, float _x_2, float _y_2, Vector3 _constant_1, Vector3 _contant_2, out Vector3 _x, out Vector3 _y) { }

	protected void tessellateGraphic(List<UIVertex> _verts) { }

	protected void tessellateQuad(List<UIVertex> _quads, int _thisQuadIdx) { }

	protected UIVertex uiVertexBerp(UIVertex v_bottomLeft, UIVertex v_topLeft, UIVertex v_topRight, UIVertex v_bottomRight, float _xTime, float _yTime) { }

	protected UIVertex uiVertexLerp(UIVertex _a, UIVertex _b, float _time) { }

	public void UpdateCurveControlPointPositions() { }

}

