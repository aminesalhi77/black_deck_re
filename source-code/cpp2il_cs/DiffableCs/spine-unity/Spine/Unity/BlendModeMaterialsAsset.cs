namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/SkeletonData Modifiers/Blend Mode Materials", order = 200)]
[Nullable(0)]
[NullableContext(1)]
public class BlendModeMaterialsAsset : SkeletonDataModifierAsset
{
	[NullableContext(0)]
	private class AtlasMaterialCache : IDisposable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
		private readonly Dictionary<KeyValuePair`2<AtlasPage, Material>, AtlasPage> cache; //Field offset: 0x10

		public AtlasMaterialCache() { }

		[NullableContext(1)]
		public AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, Material materialTemplate) { }

		public override void Dispose() { }

		[NullableContext(1)]
		private AtlasPage GetAtlasPageWithMaterial(AtlasPage originalPage, Material materialTemplate) { }

	}

	public Material multiplyMaterialTemplate; //Field offset: 0x18
	public Material screenMaterialTemplate; //Field offset: 0x20
	public Material additiveMaterialTemplate; //Field offset: 0x28
	public bool applyAdditiveMaterial; //Field offset: 0x30

	public BlendModeMaterialsAsset() { }

	public virtual void Apply(SkeletonData skeletonData) { }

	public static void ApplyMaterials(SkeletonData skeletonData, Material multiplyTemplate, Material screenTemplate, Material additiveTemplate, bool includeAdditiveSlots) { }

}

