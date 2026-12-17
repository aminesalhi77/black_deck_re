using UnityEngine;

namespace Spine.Unity;

public class FollowSkeletonUtilityRootRotation : MonoBehaviour
{
	private const float FLIP_ANGLE_THRESHOLD = 100f;

	public Transform reference;

	private Vector3 prevLocalEulerAngles;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private void CompensatePositionToYRotation()
	{
	}

	private void CompensatePositionToXRotation()
	{
	}
}
