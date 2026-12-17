namespace Coffee.UIParticleExtensions;

[Nullable(0)]
[NullableContext(1)]
internal class ModifiedMaterial
{
	[Nullable(0)]
	private class MatEntry
	{
		public Material baseMat; //Field offset: 0x10
		public Material customMat; //Field offset: 0x18
		public int count; //Field offset: 0x20
		public Texture texture; //Field offset: 0x28
		public int id; //Field offset: 0x30

		public MatEntry() { }

	}

	private static readonly List<MatEntry> s_Entries; //Field offset: 0x0

	private static ModifiedMaterial() { }

	public ModifiedMaterial() { }

	public static Material Add(Material baseMat, Texture texture, int id) { }

	private static void DestroyImmediate(object obj) { }

	public static void Remove(Material customMat) { }

}

