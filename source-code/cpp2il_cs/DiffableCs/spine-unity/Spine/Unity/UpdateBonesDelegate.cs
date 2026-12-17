namespace Spine.Unity;

public sealed class UpdateBonesDelegate : MulticastDelegate
{

	public UpdateBonesDelegate(object object, IntPtr method) { }

	[NullableContext(1)]
	public override void Invoke(ISkeletonAnimation animated) { }

}

