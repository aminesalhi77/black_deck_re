namespace Spine.Unity;

public sealed class ISkeletonAnimationDelegate : MulticastDelegate
{

	public ISkeletonAnimationDelegate(object object, IntPtr method) { }

	[NullableContext(1)]
	public override void Invoke(ISkeletonAnimation animated) { }

}

