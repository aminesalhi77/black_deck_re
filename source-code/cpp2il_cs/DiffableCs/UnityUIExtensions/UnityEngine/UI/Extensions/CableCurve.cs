namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class CableCurve
{
	private static Vector2[] emptyCurve; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_start; //Field offset: 0x10
	[SerializeField]
	private Vector2 m_end; //Field offset: 0x18
	[SerializeField]
	private float m_slack; //Field offset: 0x20
	[SerializeField]
	private int m_steps; //Field offset: 0x24
	[SerializeField]
	private bool m_regen; //Field offset: 0x28
	[SerializeField]
	private Vector2[] points; //Field offset: 0x30

	public Vector2 end
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public Vector2 midPoint
	{
		 get { } //Length: 216
	}

	public bool regenPoints
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public float slack
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public Vector2 start
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public int steps
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	private static CableCurve() { }

	public CableCurve(CableCurve v) { }

	public CableCurve(List<Vector2> inputPoints) { }

	public CableCurve(Vector2[] inputPoints) { }

	public CableCurve() { }

	public Vector2 get_end() { }

	public Vector2 get_midPoint() { }

	public bool get_regenPoints() { }

	public float get_slack() { }

	public Vector2 get_start() { }

	public int get_steps() { }

	public Vector2[] Points() { }

	public void set_end(Vector2 value) { }

	public void set_regenPoints(bool value) { }

	public void set_slack(float value) { }

	public void set_start(Vector2 value) { }

	public void set_steps(int value) { }

}

