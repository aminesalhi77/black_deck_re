using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonUtilityConstraint")]
[RequireComponent(typeof(SkeletonUtilityBone))]
[ExecuteAlways]
public abstract class SkeletonUtilityConstraint : MonoBehaviour
{
	protected SkeletonUtilityBone bone;

	protected SkeletonUtility hierarchy;

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	public abstract void DoUpdate();
}
