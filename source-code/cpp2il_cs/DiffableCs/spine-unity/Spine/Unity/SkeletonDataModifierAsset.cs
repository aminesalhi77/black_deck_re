namespace Spine.Unity;

public abstract class SkeletonDataModifierAsset : ScriptableObject
{

	protected SkeletonDataModifierAsset() { }

	[NullableContext(1)]
	public abstract void Apply(SkeletonData skeletonData) { }

}

