using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[RequireComponent(typeof(Animator))]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonMecanim-Component")]
public class SkeletonMecanim : SkeletonRenderer, ISkeletonAnimation, ISpineComponent
{
	[Serializable]
	public class MecanimTranslator
	{
		public delegate void OnClipAppliedDelegate(Animation clip, int layerIndex, float weight, float time, float lastTime, bool playsBackward);

		public enum MixMode
		{
			AlwaysMix = 0,
			MixNext = 1,
			Hard = 2
		}

		protected class ClipInfos
		{
			public bool isInterruptionActive;

			public bool isLastFrameOfInterruption;

			public int clipInfoCount;

			public int nextClipInfoCount;

			public int interruptingClipInfoCount;

			public readonly List<AnimatorClipInfo> clipInfos;

			public readonly List<AnimatorClipInfo> nextClipInfos;

			public readonly List<AnimatorClipInfo> interruptingClipInfos;

			public AnimatorStateInfo stateInfo;

			public AnimatorStateInfo nextStateInfo;

			public AnimatorStateInfo interruptingStateInfo;

			public float interruptingClipTimeAddition;
		}

		private class AnimationClipEqualityComparer : IEqualityComparer<AnimationClip>
		{
			internal static readonly IEqualityComparer<AnimationClip> Instance;

			public bool Equals(AnimationClip x, AnimationClip y)
			{
				return false;
			}

			public int GetHashCode(AnimationClip o)
			{
				return 0;
			}
		}

		private class IntEqualityComparer : IEqualityComparer<int>
		{
			internal static readonly IEqualityComparer<int> Instance;

			public bool Equals(int x, int y)
			{
				return false;
			}

			public int GetHashCode(int o)
			{
				return 0;
			}
		}

		private const float WeightEpsilon = 0.0001f;

		public bool autoReset;

		public bool useCustomMixMode;

		public MixMode[] layerMixModes;

		public MixBlend[] layerBlendModes;

		[CompilerGenerated]
		private OnClipAppliedDelegate m__OnClipApplied;

		private readonly Dictionary<int, Animation> animationTable;

		private readonly Dictionary<AnimationClip, int> clipNameHashCodeTable;

		private readonly List<Animation> previousAnimations;

		protected ClipInfos[] layerClipInfos;

		private Animator animator;

		public Animator Animator => null;

		protected event OnClipAppliedDelegate _OnClipApplied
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

		public event OnClipAppliedDelegate OnClipApplied
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Initialize(Animator animator, SkeletonDataAsset skeletonDataAsset)
		{
		}

		private bool ApplyAnimation(Skeleton skeleton, AnimatorClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, MixBlend layerBlendMode, bool useClipWeight1 = false)
		{
			return false;
		}

		private bool ApplyInterruptionAnimation(Skeleton skeleton, bool interpolateWeightTo1, AnimatorClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, MixBlend layerBlendMode, float interruptingClipTimeAddition, bool useClipWeight1 = false)
		{
			return false;
		}

		private void OnClipAppliedCallback(Animation clip, AnimatorStateInfo stateInfo, int layerIndex, float time, bool isLooping, float weight)
		{
		}

		public void Apply(Skeleton skeleton)
		{
		}

		public KeyValuePair<Animation, float> GetActiveAnimationAndTime(int layer)
		{
			return default;
		}

		private static float AnimationTime(float normalizedTime, float clipLength, bool loop, bool reversed)
		{
			return 0f;
		}

		private static float ToSpineAnimationTime(float normalizedTime, float clipLength, bool loop, bool reversed)
		{
			return 0f;
		}

		private void InitClipInfosForLayers()
		{
		}

		private void ClearClipInfosForLayers()
		{
		}

		private MixMode GetMixMode(int layer, MixBlend layerBlendMode)
		{
			return MixMode.AlwaysMix;
		}

		private void GetStateUpdatesFromAnimator(int layer)
		{
		}

		private void GetAnimatorClipInfos(int layer, out bool isInterruptionActive, out int clipInfoCount, out int nextClipInfoCount, out int interruptingClipInfoCount, out IList<AnimatorClipInfo> clipInfo, out IList<AnimatorClipInfo> nextClipInfo, out IList<AnimatorClipInfo> interruptingClipInfo, out bool shallInterpolateWeightTo1)
		{
			isInterruptionActive = default;
			clipInfoCount = default;
			nextClipInfoCount = default;
			interruptingClipInfoCount = default;
			clipInfo = null;
			nextClipInfo = null;
			interruptingClipInfo = null;
			shallInterpolateWeightTo1 = default;
		}

		private void GetAnimatorStateInfos(int layer, out bool isInterruptionActive, out AnimatorStateInfo stateInfo, out AnimatorStateInfo nextStateInfo, out AnimatorStateInfo interruptingStateInfo, out float interruptingClipTimeAddition)
		{
			isInterruptionActive = default;
			stateInfo = default;
			nextStateInfo = default;
			interruptingStateInfo = default;
			interruptingClipTimeAddition = default;
		}

		private Animation GetAnimation(AnimationClip clip)
		{
			return null;
		}
	}

	[SerializeField]
	protected MecanimTranslator translator;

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

	public MecanimTranslator Translator => null;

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

	public override void Initialize(bool overwrite, bool quiet = false)
	{
	}

	public virtual void Update()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	public virtual void Update(float deltaTime)
	{
	}

	protected void UpdateAnimation()
	{
	}

	protected void ApplyAnimation()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void OnBecameVisible()
	{
	}
}
