using UnityEngine;

namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/Animation Reference Asset", order = 100)]
public class AnimationReferenceAsset : ScriptableObject, IHasSkeletonDataAsset, ISpineComponent
{
	private const bool QuietSkeletonData = true;

	[SerializeField]
	protected SkeletonDataAsset skeletonDataAsset;

	[SpineAnimation(null, null, true, false)]
	[SerializeField]
	protected string animationName;

	private Animation animation;

	public SkeletonDataAsset SkeletonDataAsset => null;

	public Animation Animation => null;

	public void Clear()
	{
	}

	public void Initialize()
	{
	}

	public static implicit operator Animation(AnimationReferenceAsset asset)
	{
		return null;
	}
}
