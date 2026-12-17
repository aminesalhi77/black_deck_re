using UnityEngine;

namespace Spine.Unity.AnimationTools;

public static class TimelineExtensions
{
	public static Vector2 Evaluate(this TranslateTimeline timeline, float time, SkeletonData skeletonData = null)
	{
		return default;
	}

	public static Vector2 Evaluate(TranslateXTimeline xTimeline, TranslateYTimeline yTimeline, float time, SkeletonData skeletonData = null)
	{
		return default;
	}

	public static float Evaluate(this RotateTimeline timeline, float time, SkeletonData skeletonData = null)
	{
		return 0f;
	}

	public static Vector2 EvaluateTranslateXYMix(this TransformConstraintTimeline timeline, float time)
	{
		return default;
	}

	public static float EvaluateRotateMix(this TransformConstraintTimeline timeline, float time)
	{
		return 0f;
	}

	public static TranslateTimeline FindTranslateTimelineForBone(this Animation a, int boneIndex)
	{
		return null;
	}

	public static T FindTimelineForBone<T>(this Animation a, int boneIndex) where T : class, IBoneTimeline
	{
		return null;
	}

	public static TransformConstraintTimeline FindTransformConstraintTimeline(this Animation a, int transformConstraintIndex)
	{
		return null;
	}
}
