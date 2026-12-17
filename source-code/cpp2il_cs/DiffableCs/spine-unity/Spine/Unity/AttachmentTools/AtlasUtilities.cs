namespace Spine.Unity.AttachmentTools;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class AtlasUtilities
{
	[Nullable(0)]
	private struct IntAndAtlasRegionKey
	{
		private int i; //Field offset: 0x0
		private AtlasRegion region; //Field offset: 0x8

		public virtual int GetHashCode() { }

	}

	private static readonly Dictionary<AtlasRegion, Int32> existingRegions; //Field offset: 0x0
	private static readonly List<Int32> regionIndices; //Field offset: 0x8
	private static readonly List<AtlasRegion> originalRegions; //Field offset: 0x10
	private static readonly List<AtlasRegion> repackedRegions; //Field offset: 0x18
	private static List<Texture2D>[] texturesToPackAtParam; //Field offset: 0x20
	private static List<Attachment> inoutAttachments; //Field offset: 0x28
	private static Dictionary<IntAndAtlasRegionKey, Texture2D> CachedRegionTextures; //Field offset: 0x30
	private static List<Texture2D> CachedRegionTexturesList; //Field offset: 0x38

	private static AtlasUtilities() { }

	public static void ClearCache() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Init() { }

}

