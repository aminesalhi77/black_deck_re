using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof(ISkeletonAnimation))]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonUtility")]
public sealed class SkeletonUtility : MonoBehaviour
{
	public delegate void SkeletonUtilityDelegate();

	[CompilerGenerated]
	private SkeletonUtilityDelegate m_OnReset;

	public Transform boneRoot;

	public bool flipBy180DegreeRotation;

	[HideInInspector]
	public SkeletonRenderer skeletonRenderer;

	[HideInInspector]
	public SkeletonGraphic skeletonGraphic;

	[NonSerialized]
	public ISkeletonAnimation skeletonAnimation;

	private ISkeletonComponent skeletonComponent;

	[NonSerialized]
	public List<SkeletonUtilityBone> boneComponents;

	[NonSerialized]
	public List<SkeletonUtilityConstraint> constraintComponents;

	private float positionScale;

	private bool hasOverrideBones;

	private bool hasConstraints;

	private bool needToReprocessBones;

	public ISkeletonComponent SkeletonComponent => null;

	public Skeleton Skeleton => null;

	public bool IsValid => false;

	public float PositionScale => 0f;

	public event SkeletonUtilityDelegate OnReset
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

	public static PolygonCollider2D AddBoundingBoxGameObject(Skeleton skeleton, string skinName, string slotName, string attachmentName, Transform parent, bool isTrigger = true)
	{
		return null;
	}

	public static PolygonCollider2D AddBoundingBoxGameObject(string name, BoundingBoxAttachment box, Slot slot, Transform parent, bool isTrigger = true)
	{
		return null;
	}

	public static PolygonCollider2D AddBoundingBoxAsComponent(BoundingBoxAttachment box, Slot slot, GameObject gameObject, bool isTrigger = true)
	{
		return null;
	}

	public static void SetColliderPointsLocal(PolygonCollider2D collider, Slot slot, BoundingBoxAttachment box, float scale = 1f)
	{
	}

	public static Bounds GetBoundingBoxBounds(BoundingBoxAttachment boundingBox, float depth = 0f)
	{
		return default;
	}

	public static Rigidbody2D AddBoneRigidbody2D(GameObject gameObject, bool isKinematic = true, float gravityScale = 0f)
	{
		return null;
	}

	private void Update()
	{
	}

	public void ResubscribeEvents()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void HandleRendererReset(SkeletonRenderer r)
	{
	}

	private void HandleRendererReset(SkeletonGraphic g)
	{
	}

	public void RegisterBone(SkeletonUtilityBone bone)
	{
	}

	public void UnregisterBone(SkeletonUtilityBone bone)
	{
	}

	public void RegisterConstraint(SkeletonUtilityConstraint constraint)
	{
	}

	public void UnregisterConstraint(SkeletonUtilityConstraint constraint)
	{
	}

	public void CollectBones()
	{
	}

	private void UpdateLocal(ISkeletonAnimation anim)
	{
	}

	private void UpdateWorld(ISkeletonAnimation anim)
	{
	}

	private void UpdateComplete(ISkeletonAnimation anim)
	{
	}

	private void UpdateAllBones(SkeletonUtilityBone.UpdatePhase phase)
	{
	}

	public Transform GetBoneRoot()
	{
		return null;
	}

	public GameObject SpawnRoot(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		return null;
	}

	public GameObject SpawnHierarchy(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		return null;
	}

	public GameObject SpawnBoneRecursively(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		return null;
	}

	public GameObject SpawnBone(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		return null;
	}
}
