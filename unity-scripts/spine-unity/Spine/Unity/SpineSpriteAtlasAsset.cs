using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace Spine.Unity;

[CreateAssetMenu(fileName = "New Spine SpriteAtlas Asset", menuName = "Spine/Spine SpriteAtlas Asset")]
public class SpineSpriteAtlasAsset : AtlasAssetBase
{
	[Serializable]
	protected class SavedRegionInfo
	{
		public float x;

		public float y;

		public float width;

		public float height;

		public SpritePackingRotation packingRotation;
	}

	public SpriteAtlas spriteAtlasFile;

	public Material[] materials;

	protected Atlas atlas;

	public bool updateRegionsInPlayMode;

	[SerializeField]
	protected SavedRegionInfo[] savedRegions;

	public override bool IsLoaded => false;

	public override IEnumerable<Material> Materials => null;

	public override int MaterialCount => 0;

	public override Material PrimaryMaterial => null;

	public static SpineSpriteAtlasAsset CreateRuntimeInstance(SpriteAtlas spriteAtlasFile, Material[] materials, bool initialize)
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

	protected void AssignRegionsFromSavedRegions(Sprite[] sprites, Atlas usedAtlas)
	{
	}

	private Atlas LoadAtlas(SpriteAtlas spriteAtlas)
	{
		return null;
	}

	public static Texture2D AccessPackedTexture(Sprite[] sprites)
	{
		return null;
	}

	public static Sprite[] AccessPackedSprites(SpriteAtlas spriteAtlas)
	{
		return null;
	}
}
