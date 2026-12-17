using System;
using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#BoneFollowerGraphic")]
[AddComponentMenu("Spine/UI/BoneFollowerGraphic")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class BoneFollowerGraphic : MonoBehaviour
{
	public SkeletonGraphic skeletonGraphic;

	public bool initializeOnAwake;

	[SpineBone(null, "skeletonGraphic", true, false)]
	public string boneName;

	public bool followBoneRotation;

	[Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
	public bool followSkeletonFlip;

	[Tooltip("Follows the target bone's local scale.")]
	public bool followLocalScale;

	[Tooltip("Includes the parent bone's lossy world scale. BoneFollower cannot inherit rotated/skewed scale because of UnityEngine.Transform property limitations.")]
	public bool followParentWorldScale;

	public bool followXYPosition;

	public bool followZPosition;

	[Tooltip("Applies when 'Follow Skeleton Flip' is disabled but 'Follow Bone Rotation' is enabled. When flipping the skeleton by scaling its Transform, this follower's rotation is adjusted instead of its scale to follow the bone orientation. When one of the axes is flipped,  only one axis can be followed, either the X or the Y axis, which is selected here.")]
	public BoneFollower.AxisOrientation maintainedAxisOrientation;

	[NonSerialized]
	public Bone bone;

	private Transform skeletonTransform;

	private bool skeletonTransformIsParent;

	[NonSerialized]
	public bool valid;

	public SkeletonGraphic SkeletonGraphic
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

	public void Initialize()
	{
	}

	public void LateUpdate()
	{
	}
}
