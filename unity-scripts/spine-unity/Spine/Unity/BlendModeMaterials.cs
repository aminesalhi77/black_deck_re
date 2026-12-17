using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[Serializable]
public class BlendModeMaterials
{
	[Serializable]
	public class ReplacementMaterial
	{
		public string pageName;

		public Material material;
	}

	[HideInInspector]
	[SerializeField]
	protected bool requiresBlendModeMaterials;

	public bool applyAdditiveMaterial;

	public List<ReplacementMaterial> additiveMaterials;

	public List<ReplacementMaterial> multiplyMaterials;

	public List<ReplacementMaterial> screenMaterials;

	public bool RequiresBlendModeMaterials => false;

	public BlendMode BlendModeForMaterial(Material material)
	{
		return BlendMode.Normal;
	}

	public void ApplyMaterials(SkeletonData skeletonData)
	{
	}

	protected AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, List<ReplacementMaterial> replacementMaterials)
	{
		return null;
	}
}
