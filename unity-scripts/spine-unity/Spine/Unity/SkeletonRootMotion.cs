using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonRootMotion")]
public class SkeletonRootMotion : SkeletonRootMotionBase
{
	private const int DefaultAnimationTrackFlags = -1;

	public int animationTrackFlags;

	private AnimationState animationState;

	private SkeletonGraphic skeletonGraphic;

	protected override float AdditionalScale => 0f;

	public override Vector2 GetRemainingRootMotion(int trackIndex)
	{
		return default;
	}

	public override RootMotionInfo GetRootMotionInfo(int trackIndex)
	{
		return default;
	}

	protected override void Reset()
	{
	}

	protected override void Start()
	{
	}

	protected override Vector2 CalculateAnimationsMovementDelta()
	{
		return default;
	}

	protected override float CalculateAnimationsRotationDelta()
	{
		return 0f;
	}

	private void ApplyMixAlphaToDelta(ref Vector2 currentDelta, TrackEntry next, TrackEntry track)
	{
	}

	private void ApplyMixAlphaToDelta(ref float currentDelta, TrackEntry next, TrackEntry track)
	{
	}

	private void GetMixAlpha(ref float cumulatedMixAlpha, TrackEntry next, TrackEntry track)
	{
	}
}
