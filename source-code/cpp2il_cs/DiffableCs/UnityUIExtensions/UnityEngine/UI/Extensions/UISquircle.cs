namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Squircle")]
public class UISquircle : UIPrimitiveBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vector2, Vector2> <>9__11_0; //Field offset: 0x8
		public static Func<Vector2, Vector2> <>9__11_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Vector2 <OnPopulateMesh>b__11_0(Vector2 t) { }

		internal Vector2 <OnPopulateMesh>b__11_1(Vector2 t) { }

	}

	internal enum Type
	{
		Classic = 0,
		Scaled = 1,
	}

	private const float C = 1; //Field offset: 0x0
	[Space]
	public Type squircleType; //Field offset: 0x100
	[Range(1, 40)]
	public float n; //Field offset: 0x104
	[Min(0.1)]
	public float delta; //Field offset: 0x108
	public float quality; //Field offset: 0x10C
	[Min(0)]
	public float radius; //Field offset: 0x110
	private float a; //Field offset: 0x114
	private float b; //Field offset: 0x118
	[Nullable(1)]
	private List<Vector2> vert; //Field offset: 0x120

	public UISquircle() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	private float SquircleFunc(float t, bool xByY) { }

}

