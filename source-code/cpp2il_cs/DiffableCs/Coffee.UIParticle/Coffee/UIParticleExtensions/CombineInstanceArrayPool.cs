namespace Coffee.UIParticleExtensions;

[Nullable(0)]
[NullableContext(1)]
internal static class CombineInstanceArrayPool
{
	private static readonly Dictionary<Int32, CombineInstance[]> s_Pool; //Field offset: 0x0

	private static CombineInstanceArrayPool() { }

	public static CombineInstance[] Get(List<CombineInstance> src) { }

	public static CombineInstance[] Get(List<CombineInstanceEx> src, int count) { }

	public static void Init() { }

}

