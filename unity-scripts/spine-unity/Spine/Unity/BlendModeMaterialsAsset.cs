using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/SkeletonData Modifiers/Blend Mode Materials", order = 200)]
public class BlendModeMaterialsAsset : SkeletonDataModifierAsset
{
	private class AtlasMaterialCache : IDisposable
	{
		private readonly Dictionary<KeyValuePair<AtlasPage, Material>, AtlasPage> cache;

		public AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, Material materialTemplate)
		{
			return null;
		}

		private AtlasPage GetAtlasPageWithMaterial(AtlasPage originalPage, Material materialTemplate)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}

	public Material multiplyMaterialTemplate;

	public Material screenMaterialTemplate;

	public Material additiveMaterialTemplate;

	public bool applyAdditiveMaterial;

	public override void Apply(SkeletonData skeletonData)
	{
	}

	public static void ApplyMaterials(SkeletonData skeletonData, Material multiplyTemplate, Material screenTemplate, Material additiveTemplate, bool includeAdditiveSlots)
	{
	}
}
