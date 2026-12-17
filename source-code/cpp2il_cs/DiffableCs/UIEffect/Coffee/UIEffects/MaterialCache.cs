namespace Coffee.UIEffects;

public class MaterialCache
{
	private class MaterialEntry
	{
		[Nullable(1)]
		public Material material; //Field offset: 0x10
		public int referenceCount; //Field offset: 0x18

		public MaterialEntry() { }

		public void Release() { }

	}

	[Nullable(1)]
	private static Dictionary<Hash128, MaterialEntry> materialMap; //Field offset: 0x0

	private static MaterialCache() { }

	public MaterialCache() { }

	[NullableContext(1)]
	public static Material Register(Material baseMaterial, Hash128 hash, Action<Material, Graphic> onModifyMaterial, Graphic graphic) { }

	public static void Unregister(Hash128 hash) { }

}

