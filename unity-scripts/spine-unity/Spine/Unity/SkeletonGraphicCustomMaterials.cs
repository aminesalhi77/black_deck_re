using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[ExecuteAlways]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonGraphicCustomMaterials")]
public class SkeletonGraphicCustomMaterials : MonoBehaviour
{
	[Serializable]
	public struct AtlasMaterialOverride : IEquatable<AtlasMaterialOverride>
	{
		public bool overrideEnabled;

		public Texture originalTexture;

		public Material replacementMaterial;

		public bool Equals(AtlasMaterialOverride other)
		{
			return false;
		}
	}

	[Serializable]
	public struct AtlasTextureOverride : IEquatable<AtlasTextureOverride>
	{
		public bool overrideEnabled;

		public Texture originalTexture;

		public Texture replacementTexture;

		public bool Equals(AtlasTextureOverride other)
		{
			return false;
		}
	}

	public SkeletonGraphic skeletonGraphic;

	[SerializeField]
	protected List<AtlasMaterialOverride> customMaterialOverrides;

	[SerializeField]
	protected List<AtlasTextureOverride> customTextureOverrides;

	private void SetCustomMaterialOverrides()
	{
	}

	private void RemoveCustomMaterialOverrides()
	{
	}

	private void SetCustomTextureOverrides()
	{
	}

	private void RemoveCustomTextureOverrides()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
