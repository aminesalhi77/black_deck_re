namespace UnityEngine.Localization.Tables;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AssetTable : DetailedLocalizationTable<AssetTableEntry>, IPreloadRequired
{
	private AsyncOperationHandle m_PreloadOperationHandle; //Field offset: 0x48

	public override AsyncOperationHandle PreloadOperation
	{
		 get { } //Length: 112
	}

	private ResourceManager ResourceManager
	{
		private get { } //Length: 4
	}

	public AssetTable() { }

	public virtual AssetTableEntry CreateTableEntry() { }

	public override AsyncOperationHandle get_PreloadOperation() { }

	private ResourceManager get_ResourceManager() { }

	[NullableContext(0)]
	public AsyncOperationHandle<TObject> GetAssetAsync(TableEntryReference entryReference) { }

	internal AsyncOperationHandle<TObject> GetAssetAsync(AssetTableEntry entry) { }

	private AsyncOperationHandle PreloadAssets() { }

	public void ReleaseAsset(AssetTableEntry entry) { }

	public void ReleaseAsset(TableEntryReference entry) { }

	public void ReleaseAssets() { }

}

