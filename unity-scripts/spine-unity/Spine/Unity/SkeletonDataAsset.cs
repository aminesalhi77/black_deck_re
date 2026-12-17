using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[CreateAssetMenu(fileName = "New SkeletonDataAsset", menuName = "Spine/SkeletonData Asset")]
public class SkeletonDataAsset : ScriptableObject
{
	public AtlasAssetBase[] atlasAssets;

	public float scale;

	public TextAsset skeletonJSON;

	public bool isUpgradingBlendModeMaterials;

	public BlendModeMaterials blendModeMaterials;

	[Tooltip("Use SkeletonDataModifierAssets to apply changes to the SkeletonData after being loaded, such as apply blend mode Materials to Attachments under slots with special blend modes.")]
	public List<SkeletonDataModifierAsset> skeletonDataModifiers;

	[SpineAnimation(null, null, false, false)]
	public string[] fromAnimation;

	[SpineAnimation(null, null, false, false)]
	public string[] toAnimation;

	public float[] duration;

	public float defaultMix;

	public RuntimeAnimatorController controller;

	private SkeletonData skeletonData;

	private AnimationStateData stateData;

	public bool IsLoaded => false;

	private void Reset()
	{
	}

	public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase atlasAsset, bool initialize, float scale = 0.01f)
	{
		return null;
	}

	public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase[] atlasAssets, bool initialize, float scale = 0.01f)
	{
		return null;
	}

	public void Clear()
	{
	}

	public AnimationStateData GetAnimationStateData()
	{
		return null;
	}

	public SkeletonData GetSkeletonData(bool quiet)
	{
		return null;
	}

	internal void InitializeWithData(SkeletonData sd)
	{
	}

	public void FillStateData(bool quiet = false)
	{
	}

	internal Atlas[] GetAtlasArray()
	{
		return null;
	}

	internal static SkeletonData ReadSkeletonData(byte[] bytes, AttachmentLoader attachmentLoader, float scale)
	{
		return null;
	}

	internal static SkeletonData ReadSkeletonData(string text, AttachmentLoader attachmentLoader, float scale)
	{
		return null;
	}
}
