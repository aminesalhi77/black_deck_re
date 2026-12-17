using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonMecanimRootMotion")]
public class SkeletonMecanimRootMotion : SkeletonRootMotionBase
{
	private const int DefaultMecanimLayerFlags = -1;

	public int mecanimLayerFlags;

	protected Vector2 movementDelta;

	protected float rotationDelta;

	private SkeletonMecanim skeletonMecanim;

	public SkeletonMecanim SkeletonMecanim => null;

	public override Vector2 GetRemainingRootMotion(int layerIndex)
	{
		return default;
	}

	public override RootMotionInfo GetRootMotionInfo(int layerIndex)
	{
		return default;
	}

	protected override void Reset()
	{
	}

	protected override void Start()
	{
	}

	private void OnClipApplied(Animation animation, int layerIndex, float weight, float time, float lastTime, bool playsBackward)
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
}
