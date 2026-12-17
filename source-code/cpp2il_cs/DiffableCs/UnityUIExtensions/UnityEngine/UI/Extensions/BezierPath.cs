namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class BezierPath
{
	public int SegmentsPerCurve; //Field offset: 0x10
	public float MINIMUM_SQR_DISTANCE; //Field offset: 0x14
	public float DIVISION_THRESHOLD; //Field offset: 0x18
	private List<Vector2> controlPoints; //Field offset: 0x20
	private int curveCount; //Field offset: 0x28

	public BezierPath() { }

	public Vector2 CalculateBezierPoint(int curveIndex, float t) { }

	private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3) { }

	private List<Vector2> FindDrawingPoints(int curveIndex) { }

	private int FindDrawingPoints(int curveIndex, float t0, float t1, List<Vector2> pointList, int insertionIndex) { }

	public List<Vector2> GetControlPoints() { }

	public List<Vector2> GetDrawingPoints0() { }

	public List<Vector2> GetDrawingPoints1() { }

	public List<Vector2> GetDrawingPoints2() { }

	public void Interpolate(List<Vector2> segmentPoints, float scale) { }

	public void SamplePoints(List<Vector2> sourcePoints, float minSqrDistance, float maxSqrDistance, float scale) { }

	public void SetControlPoints(List<Vector2> newControlPoints) { }

	public void SetControlPoints(Vector2[] newControlPoints) { }

}

