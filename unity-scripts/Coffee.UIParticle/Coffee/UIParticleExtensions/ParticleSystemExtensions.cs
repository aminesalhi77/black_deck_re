using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal static class ParticleSystemExtensions
{
	public static void SortForRendering(this List<ParticleSystem> self, Transform transform, bool sortByMaterial)
	{
	}

	private static int GetIndex(IList<ParticleSystem> list, UnityEngine.Object ps)
	{
		return 0;
	}

	public static long GetMaterialHash(this ParticleSystem self, bool trail)
	{
		return 0L;
	}

	public static Texture2D GetTextureForSprite(this ParticleSystem self)
	{
		return null;
	}

	public static void Exec(this List<ParticleSystem> self, Action<ParticleSystem> action)
	{
	}
}
