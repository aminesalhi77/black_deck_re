using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.AttachmentTools;

public static class AtlasUtilities
{
	private struct IntAndAtlasRegionKey
	{
		private int i;

		private AtlasRegion region;

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private static readonly Dictionary<AtlasRegion, int> existingRegions;

	private static readonly List<int> regionIndices;

	private static readonly List<AtlasRegion> originalRegions;

	private static readonly List<AtlasRegion> repackedRegions;

	private static List<Texture2D>[] texturesToPackAtParam;

	private static List<Attachment> inoutAttachments;

	private static Dictionary<IntAndAtlasRegionKey, Texture2D> CachedRegionTextures;

	private static List<Texture2D> CachedRegionTexturesList;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Init()
	{
	}

	public static void ClearCache()
	{
	}
}
