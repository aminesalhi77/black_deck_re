namespace UnityEngine.Localization;

public abstract class LocalizedAssetBase : LocalizedReference
{

	protected LocalizedAssetBase() { }

	public abstract AsyncOperationHandle<Object> LoadAssetAsObjectAsync() { }

	public abstract AsyncOperationHandle<TObject> LoadAssetAsync() { }

}

