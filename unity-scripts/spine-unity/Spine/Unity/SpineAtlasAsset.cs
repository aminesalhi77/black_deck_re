using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[CreateAssetMenu(fileName = "New Spine Atlas Asset", menuName = "Spine/Spine Atlas Asset")]
public class SpineAtlasAsset : AtlasAssetBase
{
	public TextAsset atlasFile;

	public Material[] materials;

	public TextureLoader customTextureLoader;

	protected Atlas atlas;

	public override bool IsLoaded => false;

	public override IEnumerable<Material> Materials => null;

	public override int MaterialCount => 0;

	public override Material PrimaryMaterial => null;

	public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Material[] materials, bool initialize, Func<SpineAtlasAsset, TextureLoader> newCustomTextureLoader = null)
	{
		return null;
	}

	public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Texture2D[] textures, Material materialPropertySource, bool initialize, Func<SpineAtlasAsset, TextureLoader> newCustomTextureLoader = null)
	{
		return null;
	}

	public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Texture2D[] textures, Shader shader, bool initialize, Func<SpineAtlasAsset, TextureLoader> newCustomTextureLoader = null)
	{
		return null;
	}

	private void Reset()
	{
	}

	public override void Clear()
	{
	}

	public override Atlas GetAtlas(bool onlyMetaData = false)
	{
		return null;
	}

	public Mesh GenerateMesh(string name, Mesh mesh, out Material material, float scale = 0.01f)
	{
		material = null;
		return null;
	}
}
