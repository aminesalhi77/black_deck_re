namespace Coffee.UIParticleExtensions;

[Nullable(0)]
[NullableContext(1)]
internal static class MeshHelper
{
	[CompilerGenerated]
	private static List<Boolean> <activeMeshIndices>k__BackingField; //Field offset: 0x0
	private static readonly List<CombineInstanceEx> s_CachedInstance; //Field offset: 0x8
	private static int count; //Field offset: 0x10

	public private static List<Boolean> activeMeshIndices
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private static MeshHelper() { }

	public static void Clear() { }

	public static void CombineMesh(Mesh result) { }

	public static void DiscardTemporaryMesh(Mesh mesh) { }

	private static CombineInstanceEx Get(int index, long hash) { }

	[CompilerGenerated]
	public static List<Boolean> get_activeMeshIndices() { }

	public static Mesh GetTemporaryMesh() { }

	public static void Init() { }

	public static void Push(int index, long hash, Mesh mesh, Matrix4x4 transform) { }

	[CompilerGenerated]
	private static void set_activeMeshIndices(List<Boolean> value) { }

}

