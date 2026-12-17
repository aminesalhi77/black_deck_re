namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class Triangulator
{
	private List<Vector2> m_points; //Field offset: 0x10

	public Triangulator(Vector2[] points) { }

	private float Area() { }

	private bool InsideTriangle(Vector2 A, Vector2 B, Vector2 C, Vector2 P) { }

	private bool Snip(int u, int v, int w, int n, Int32[] V) { }

	public Int32[] Triangulate() { }

}

