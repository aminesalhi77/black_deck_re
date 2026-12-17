namespace Coffee.UIParticleExtensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ParticleSystemExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ParticleSystem> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Exec>b__4_0(ParticleSystem p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public Transform transform; //Field offset: 0x10
		public bool sortByMaterial; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<ParticleSystem> self; //Field offset: 0x20

		public <>c__DisplayClass0_0() { }

		internal int <SortForRendering>b__0(ParticleSystem a, ParticleSystem b) { }

	}


	[Extension]
	public static void Exec(List<ParticleSystem> self, Action<ParticleSystem> action) { }

	private static int GetIndex(IList<ParticleSystem> list, object ps) { }

	[Extension]
	public static long GetMaterialHash(ParticleSystem self, bool trail) { }

	[Extension]
	public static Texture2D GetTextureForSprite(ParticleSystem self) { }

	[Extension]
	public static void SortForRendering(List<ParticleSystem> self, Transform transform, bool sortByMaterial) { }

}

