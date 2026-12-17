namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class CUIBezierCurve : MonoBehaviour
{
	public static readonly int CubicBezierCurvePtNum; //Field offset: 0x0
	[SerializeField]
	protected Vector3[] controlPoints; //Field offset: 0x20
	public Action OnRefresh; //Field offset: 0x28

	public Vector3[] ControlPoints
	{
		 get { } //Length: 8
	}

	private static CUIBezierCurve() { }

	public CUIBezierCurve() { }

	public Vector3[] get_ControlPoints() { }

	public Vector3 GetPoint(float _time) { }

	public Vector3 GetTangent(float _time) { }

	public void Refresh() { }

	public void ReportSet() { }

}

