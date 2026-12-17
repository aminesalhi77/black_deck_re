namespace Spine.Unity;

public interface ISkeletonAnimation : ISpineComponent
{
	UpdateTiming UpdateTiming { get; }

	event UpdateBonesDelegate UpdateLocal;

	event UpdateBonesDelegate UpdateWorld;

	event UpdateBonesDelegate UpdateComplete;
}
