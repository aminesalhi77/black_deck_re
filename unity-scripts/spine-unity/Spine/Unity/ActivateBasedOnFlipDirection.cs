using UnityEngine;

namespace Spine.Unity;

public class ActivateBasedOnFlipDirection : MonoBehaviour
{
	public SkeletonRenderer skeletonRenderer;

	public SkeletonGraphic skeletonGraphic;

	public GameObject activeOnNormalX;

	public GameObject activeOnFlippedX;

	private HingeJoint2D[] jointsNormalX;

	private HingeJoint2D[] jointsFlippedX;

	private ISkeletonComponent skeletonComponent;

	private bool wasFlippedXBefore;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private void HandleFlip(bool isFlippedX)
	{
	}

	private void ResetJointPositions(HingeJoint2D[] joints)
	{
	}

	private void CompensateMovementAfterFlipX(Transform toActivate, Transform toDeactivate)
	{
	}
}
