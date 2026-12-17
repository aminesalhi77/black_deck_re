namespace UnityEngine.Localization.Tables;

[Nullable(0)]
[NullableContext(1)]
public class AssetTableEntry : TableEntry
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	private AsyncOperationHandle<Object[]> <PreloadAsyncOperation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private AsyncOperationHandle <AsyncOperation>k__BackingField; //Field offset: 0x40
	private string m_GuidCache; //Field offset: 0x58
	private string m_SubAssetNameCache; //Field offset: 0x60

	public string Address
	{
		 get { } //Length: 28
		 set { } //Length: 64
	}

	internal AsyncOperationHandle AsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	public string Guid
	{
		 get { } //Length: 68
		 set { } //Length: 4
	}

	public bool IsEmpty
	{
		 get { } //Length: 32
	}

	public bool IsSubAsset
	{
		 get { } //Length: 28
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	internal AsyncOperationHandle<Object[]> PreloadAsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	public string SubAssetName
	{
		 get { } //Length: 68
	}

	internal AssetTableEntry() { }

	public string get_Address() { }

	[CompilerGenerated]
	internal AsyncOperationHandle get_AsyncOperation() { }

	public string get_Guid() { }

	public bool get_IsEmpty() { }

	public bool get_IsSubAsset() { }

	[CompilerGenerated]
	internal AsyncOperationHandle<Object[]> get_PreloadAsyncOperation() { }

	public string get_SubAssetName() { }

	internal Type GetExpectedType() { }

	public void RemoveFromTable() { }

	public void set_Address(string value) { }

	[CompilerGenerated]
	internal void set_AsyncOperation(AsyncOperationHandle value) { }

	public void set_Guid(string value) { }

	[CompilerGenerated]
	internal void set_PreloadAsyncOperation(AsyncOperationHandle<Object[]> value) { }

	public void SetAssetOverride(T asset) { }

}

