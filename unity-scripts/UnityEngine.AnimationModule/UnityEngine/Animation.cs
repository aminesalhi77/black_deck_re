using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

[NativeHeader("Modules/Animation/Animation.h")]
public sealed class Animation : Behaviour, IEnumerable
{
	private sealed class Enumerator : IEnumerator
	{
		private Animation m_Outer;

		private int m_CurrentIndex;

		public object Current => null;

		internal Enumerator(Animation outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public AnimationClip clip
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool playAutomatically
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public WrapMode wrapMode
	{
		get
		{
			return WrapMode.Default;
		}
		set
		{
		}
	}

	public bool isPlaying
	{
		[NativeName("IsPlaying")]
		get
		{
			return false;
		}
	}

	public AnimationState this[string name] => null;

	public bool animatePhysics
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("Use cullingType instead")]
	public bool animateOnlyIfVisible
	{
		[FreeFunction("AnimationBindings::GetAnimateOnlyIfVisible", HasExplicitThis = true)]
		get
		{
			return false;
		}
		[FreeFunction("AnimationBindings::SetAnimateOnlyIfVisible", HasExplicitThis = true)]
		set
		{
		}
	}

	public AnimationCullingType cullingType
	{
		get
		{
			return AnimationCullingType.AlwaysAnimate;
		}
		set
		{
		}
	}

	public Bounds localBounds
	{
		[NativeName("GetLocalAABB")]
		get
		{
			return default;
		}
		[NativeName("SetLocalAABB")]
		set
		{
		}
	}

	public void Stop()
	{
	}

	public void Stop(string name)
	{
	}

	[NativeName("Stop")]
	private void StopNamed(string name)
	{
	}

	public void Rewind()
	{
	}

	public void Rewind(string name)
	{
	}

	[NativeName("Rewind")]
	private void RewindNamed(string name)
	{
	}

	public void Sample()
	{
	}

	public bool IsPlaying(string name)
	{
		return false;
	}

	[ExcludeFromDocs]
	public bool Play()
	{
		return false;
	}

	public bool Play([DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
	{
		return false;
	}

	[NativeName("Play")]
	private bool PlayDefaultAnimation(PlayMode mode)
	{
		return false;
	}

	[ExcludeFromDocs]
	public bool Play(string animation)
	{
		return false;
	}

	public bool Play(string animation, [DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
	{
		return false;
	}

	[ExcludeFromDocs]
	public void CrossFade(string animation)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(string animation, float fadeLength)
	{
	}

	public void CrossFade(string animation, [DefaultValue("0.3F")] float fadeLength, [DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
	{
	}

	[ExcludeFromDocs]
	public void Blend(string animation)
	{
	}

	[ExcludeFromDocs]
	public void Blend(string animation, float targetWeight)
	{
	}

	public void Blend(string animation, [DefaultValue("1.0F")] float targetWeight, [DefaultValue("0.3F")] float fadeLength)
	{
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation, float fadeLength)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue)
	{
		return null;
	}

	[FreeFunction("AnimationBindings::CrossFadeQueuedImpl", HasExplicitThis = true)]
	public AnimationState CrossFadeQueued(string animation, [DefaultValue("0.3F")] float fadeLength, [DefaultValue("QueueMode.CompleteOthers")] QueueMode queue, [DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState PlayQueued(string animation)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState PlayQueued(string animation, QueueMode queue)
	{
		return null;
	}

	[FreeFunction("AnimationBindings::PlayQueuedImpl", HasExplicitThis = true)]
	public AnimationState PlayQueued(string animation, [DefaultValue("QueueMode.CompleteOthers")] QueueMode queue, [DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
	{
		return null;
	}

	public void AddClip(AnimationClip clip, string newName)
	{
	}

	[ExcludeFromDocs]
	public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame)
	{
	}

	public void AddClip([NotNull("NullExceptionObject")] AnimationClip clip, string newName, int firstFrame, int lastFrame, [DefaultValue("false")] bool addLoopFrame)
	{
	}

	public void RemoveClip([NotNull("NullExceptionObject")] AnimationClip clip)
	{
	}

	public void RemoveClip(string clipName)
	{
	}

	[NativeName("RemoveClip")]
	private void RemoveClipNamed(string clipName)
	{
	}

	public int GetClipCount()
	{
		return 0;
	}

	[Obsolete("use PlayMode instead of AnimationPlayMode.")]
	public bool Play(AnimationPlayMode mode)
	{
		return false;
	}

	[Obsolete("use PlayMode instead of AnimationPlayMode.")]
	public bool Play(string animation, AnimationPlayMode mode)
	{
		return false;
	}

	public void SyncLayer(int layer)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[FreeFunction("AnimationBindings::GetState", HasExplicitThis = true)]
	internal AnimationState GetState(string name)
	{
		return null;
	}

	[FreeFunction("AnimationBindings::GetStateAtIndex", HasExplicitThis = true, ThrowsException = true)]
	internal AnimationState GetStateAtIndex(int index)
	{
		return null;
	}

	[NativeName("GetAnimationStateCount")]
	internal int GetStateCount()
	{
		return 0;
	}

	public AnimationClip GetClip(string name)
	{
		return null;
	}

	[SpecialName]
	private void get_localBounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localBounds_Injected(ref Bounds value)
	{
	}
}
