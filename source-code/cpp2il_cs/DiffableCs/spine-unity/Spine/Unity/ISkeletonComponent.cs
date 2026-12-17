namespace Spine.Unity;

[NullableContext(1)]
public interface ISkeletonComponent : ISpineComponent
{

	public Skeleton Skeleton
	{
		 get { } //Length: 0
	}

	public Skeleton get_Skeleton() { }

}

