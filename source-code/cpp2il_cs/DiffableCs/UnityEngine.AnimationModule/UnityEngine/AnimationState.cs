namespace UnityEngine;

[NativeHeader("Modules/Animation/AnimationState.h")]
[UsedByNativeCode]
public sealed class AnimationState : TrackedReference
{

	public AnimationClip clip
	{
		 get { } //Length: 60
	}

	public AnimationState() { }

	public AnimationClip get_clip() { }

}

