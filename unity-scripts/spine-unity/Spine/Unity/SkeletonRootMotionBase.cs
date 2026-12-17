using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[DefaultExecutionOrder(1)]
public abstract class SkeletonRootMotionBase : MonoBehaviour
{
	public delegate void RootMotionDelegate(SkeletonRootMotionBase component, Vector2 translation, float rotation);

	public struct RootMotionInfo
	{
		public Vector2 start;

		public Vector2 current;

		public Vector2 mid;

		public Vector2 end;

		public bool timeIsPastMid;
	}

	[SerializeField]
	[SpineBone(null, null, true, false)]
	protected string rootMotionBoneName;

	public bool transformPositionX;

	public bool transformPositionY;

	public bool transformRotation;

	public float rootMotionScaleX;

	public float rootMotionScaleY;

	public float rootMotionScaleRotation;

	public float rootMotionTranslateXPerY;

	public float rootMotionTranslateYPerX;

	[Header("Optional")]
	public Rigidbody2D rigidBody2D;

	public bool applyRigidbody2DGravity;

	public Rigidbody rigidBody;

	[CompilerGenerated]
	private RootMotionDelegate m_ProcessRootMotionOverride;

	[CompilerGenerated]
	private RootMotionDelegate m_PhysicsUpdateRootMotionOverride;

	public bool disableOnOverride;

	protected ISkeletonComponent skeletonComponent;

	protected Bone rootMotionBone;

	protected int rootMotionBoneIndex;

	protected List<int> transformConstraintIndices;

	protected List<Vector2> transformConstraintLastPos;

	protected List<float> transformConstraintLastRotation;

	protected List<Bone> topLevelBones;

	protected Vector2 initialOffset;

	protected bool accumulatedUntilFixedUpdate;

	protected Vector2 tempSkeletonDisplacement;

	protected Vector3 rigidbodyDisplacement;

	protected Vector3 previousRigidbodyRootMotion;

	protected Vector2 additionalRigidbody2DMovement;

	protected Quaternion rigidbodyLocalRotation;

	protected float rigidbody2DRotation;

	protected float initialOffsetRotation;

	protected float tempSkeletonRotation;

	public Bone RootMotionBone => null;

	public bool UsesRigidbody => false;

	public Vector2 PreviousRigidbodyRootMotion2D => default;

	public Vector3 PreviousRigidbodyRootMotion3D => default;

	public Vector2 AdditionalRigidbody2DMovement
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	protected bool SkeletonAnimationUsesFixedUpdate => false;

	protected virtual float AdditionalScale => 0f;

	public ISkeletonComponent TargetSkeletonComponent => null;

	public ISkeletonAnimation TargetSkeletonAnimationComponent => null;

	public event RootMotionDelegate ProcessRootMotionOverride
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event RootMotionDelegate PhysicsUpdateRootMotionOverride
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	protected virtual void Reset()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	protected virtual void PhysicsUpdate(bool skeletonAnimationUsesFixedUpdate)
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected void FindRigidbodyComponent()
	{
	}

	protected abstract Vector2 CalculateAnimationsMovementDelta();

	protected virtual float CalculateAnimationsRotationDelta()
	{
		return 0f;
	}

	public abstract Vector2 GetRemainingRootMotion(int trackIndex = 0);

	public abstract RootMotionInfo GetRootMotionInfo(int trackIndex = 0);

	public void SetRootMotionBone(string name)
	{
	}

	public void AdjustRootMotionToDistance(Vector2 distanceToTarget, int trackIndex = 0, bool adjustX = true, bool adjustY = true, float minX = 0f, float maxX = float.MaxValue, float minY = 0f, float maxY = float.MaxValue, bool allowXTranslation = false, bool allowYTranslation = false)
	{
	}

	public Vector2 GetAnimationRootMotion(Animation animation)
	{
		return default;
	}

	public Vector2 GetAnimationRootMotion(float startTime, float endTime, Animation animation)
	{
		return default;
	}

	public float GetAnimationRootMotionRotation(Animation animation)
	{
		return 0f;
	}

	public float GetAnimationRootMotionRotation(float startTime, float endTime, Animation animation)
	{
		return 0f;
	}

	private void ApplyConstraintToPos(Animation animation, TransformConstraint constraint, int constraintIndex, float time, bool useLastConstraintPos, ref Vector2 pos)
	{
	}

	private void ApplyConstraintToRotation(Animation animation, TransformConstraint constraint, int constraintIndex, float time, bool useLastConstraintRotation, ref float rotation)
	{
	}

	private void UpdateLastConstraintPos(TransformConstraint[] transformConstraintsItems)
	{
	}

	private void UpdateLastConstraintRotation(TransformConstraint[] transformConstraintsItems)
	{
	}

	public RootMotionInfo GetAnimationRootMotionInfo(Animation animation, float currentTime)
	{
		return default;
	}

	private int GetConstraintLastPosIndex(int constraintIndex)
	{
		return 0;
	}

	private void FindTransformConstraintsAffectingBone()
	{
	}

	private Vector2 GetTimelineMovementDelta(float startTime, float endTime, TranslateXTimeline xTimeline, TranslateYTimeline yTimeline, Animation animation)
	{
		return default;
	}

	private void GatherTopLevelBones()
	{
	}

	private void HandleUpdateLocal(ISkeletonAnimation animatedSkeletonComponent)
	{
	}

	private void ApplyRootMotion(Vector2 skeletonTranslationDelta, float skeletonRotationDelta, Vector2 parentBoneScale, bool skeletonAnimationUsesFixedUpdate)
	{
	}

	private void ApplyTransformConstraints()
	{
	}

	private Vector2 GetScaleAffectingRootMotion()
	{
		return default;
	}

	private Vector2 GetScaleAffectingRootMotion(out Vector2 parentBoneScale)
	{
		parentBoneScale = default;
		return default;
	}

	private Vector2 GetSkeletonSpaceMovementDelta(Vector2 boneLocalDelta, out Vector2 parentBoneScale, out Vector2 totalScale)
	{
		parentBoneScale = default;
		totalScale = default;
		return default;
	}

	private float GetSkeletonSpaceRotationDelta(float boneLocalDelta, Vector2 totalScaleAffectingRootMotion)
	{
		return 0f;
	}

	private void SetEffectiveBoneOffsetsTo(Vector2 displacementSkeletonSpace, float rotationSkeletonSpace, Vector2 parentBoneScale)
	{
	}

	private void ClearEffectiveBoneOffsets(Vector2 parentBoneScale)
	{
	}

	private void ClearRigidbodyTempMovement()
	{
	}
}
