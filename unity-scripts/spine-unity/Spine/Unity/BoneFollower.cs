using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#BoneFollower")]
[AddComponentMenu("Spine/BoneFollower")]
[ExecuteAlways]
public class BoneFollower : MonoBehaviour
{
	public enum AxisOrientation
	{
		XAxis = 1,
		YAxis = 2
	}

	public SkeletonRenderer skeletonRenderer;

	[SpineBone(null, "skeletonRenderer", true, false)]
	public string boneName;

	public bool followXYPosition;

	public bool followZPosition;

	public bool followBoneRotation;

	[Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
	public bool followSkeletonFlip;

	[Tooltip("Follows the target bone's local scale.")]
	[FormerlySerializedAs("followScale")]
	public bool followLocalScale;

	[Tooltip("Includes the parent bone's lossy world scale. BoneFollower cannot inherit rotated/skewed scale because of UnityEngine.Transform property limitations.")]
	public bool followParentWorldScale;

	[Tooltip("Applies when 'Follow Skeleton Flip' is disabled but 'Follow Bone Rotation' is enabled. When flipping the skeleton by scaling its Transform, this follower's rotation is adjusted instead of its scale to follow the bone orientation. When one of the axes is flipped,  only one axis can be followed, either the X or the Y axis, which is selected here.")]
	public AxisOrientation maintainedAxisOrientation;

	[FormerlySerializedAs("resetOnAwake")]
	public bool initializeOnAwake;

	[NonSerialized]
	public bool valid;

	[NonSerialized]
	public Bone bone;

	private Transform skeletonTransform;

	private bool skeletonTransformIsParent;

	public SkeletonRenderer SkeletonRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool SetBone(string name)
	{
		return false;
	}

	public void Awake()
	{
	}

	public void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer)
	{
	}

	public void Initialize()
	{
	}

	private void OnDestroy()
	{
	}

	public void LateUpdate()
	{
	}
}
