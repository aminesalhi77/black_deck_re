namespace UnityEngine.AddressableAssets;

[Nullable(0)]
[NullableContext(1)]
public class AssetReferenceT : AssetReference
{

	public AssetReferenceT`1(string guid) { }

	[Obsolete]
	public AsyncOperationHandle<TObject> LoadAsset() { }

	public override AsyncOperationHandle<TObject> LoadAssetAsync() { }

	public virtual bool ValidateAsset(object obj) { }

	public virtual bool ValidateAsset(string mainAssetPath) { }

}

