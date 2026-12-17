namespace Coffee.UIParticleExtensions;

[Nullable(0)]
[NullableContext(1)]
internal static class MeshPool
{
	private static readonly Stack<Mesh> s_Pool; //Field offset: 0x0
	private static readonly HashSet<Int32> s_HashPool; //Field offset: 0x8

	private static MeshPool() { }

	public static void Init() { }

	public static Mesh Rent() { }

	public static void Return(Mesh mesh) { }

}

