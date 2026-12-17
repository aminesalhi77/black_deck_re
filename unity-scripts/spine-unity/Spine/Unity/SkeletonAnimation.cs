using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonAnimation-Component")]
[AddComponentMenu("Spine/SkeletonAnimation")]
[ExecuteAlways]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation, ISpineComponent, IAnimationStateComponent
{
	public AnimationState state;

	private bool wasUpdatedAfterInit;

	[CompilerGenerated]
	private ISkeletonAnimationDelegate m__OnAnimationRebuild;

	[CompilerGenerated]
	private UpdateBonesDelegate m__BeforeApply;

	[CompilerGenerated]
	private UpdateBonesDelegate m__UpdateLocal;

	[CompilerGenerated]
	private UpdateBonesDelegate m__UpdateWorld;

	[CompilerGenerated]
	private UpdateBonesDelegate m__UpdateComplete;

	[SerializeField]
	protected UpdateTiming updateTiming;

	[SerializeField]
	protected bool unscaledTime;

	[SpineAnimation(null, null, true, false)]
	[SerializeField]
	private string _animationName;

	public bool loop;

	public float timeScale;

	public AnimationState AnimationState => null;

	public UpdateTiming UpdateTiming
	{
		get
		{
			return UpdateTiming.ManualUpdate;
		}
		set
		{
		}
	}

	public bool UnscaledTime
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string AnimationName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected event ISkeletonAnimationDelegate _OnAnimationRebuild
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

	protected event UpdateBonesDelegate _BeforeApply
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

	protected event UpdateBonesDelegate _UpdateLocal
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

	protected event UpdateBonesDelegate _UpdateWorld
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

	protected event UpdateBonesDelegate _UpdateComplete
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

	public event ISkeletonAnimationDelegate OnAnimationRebuild
	{
		add
		{
		}
		remove
		{
		}
	}

	public event UpdateBonesDelegate BeforeApply
	{
		add
		{
		}
		remove
		{
		}
	}

	public event UpdateBonesDelegate UpdateLocal
	{
		add
		{
		}
		remove
		{
		}
	}

	public event UpdateBonesDelegate UpdateWorld
	{
		add
		{
		}
		remove
		{
		}
	}

	public event UpdateBonesDelegate UpdateComplete
	{
		add
		{
		}
		remove
		{
		}
	}

	public static SkeletonAnimation AddToGameObject(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false)
	{
		return null;
	}

	public static SkeletonAnimation NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset, bool quiet = false)
	{
		return null;
	}

	public override void ClearState()
	{
	}

	public override void Initialize(bool overwrite, bool quiet = false)
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	public void Update(float deltaTime)
	{
	}

	protected void UpdateAnimationStatus(float deltaTime)
	{
	}

	protected void ApplyAnimation()
	{
	}

	public void AfterAnimationApplied()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void OnBecameVisible()
	{
	}
}
