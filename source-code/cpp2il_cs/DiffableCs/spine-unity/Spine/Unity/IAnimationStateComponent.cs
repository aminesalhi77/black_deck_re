namespace Spine.Unity;

[NullableContext(1)]
public interface IAnimationStateComponent : ISpineComponent
{

	public AnimationState AnimationState
	{
		 get { } //Length: 0
	}

	public AnimationState get_AnimationState() { }

}

