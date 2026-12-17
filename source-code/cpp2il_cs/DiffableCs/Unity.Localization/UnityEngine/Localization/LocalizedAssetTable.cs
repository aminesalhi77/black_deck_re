namespace UnityEngine.Localization;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LocalizedAssetTable : LocalizedTable<AssetTable, AssetTableEntry>
{

	protected virtual LocalizedDatabase<AssetTable, AssetTableEntry> Database
	{
		 get { } //Length: 8
	}

	public LocalizedAssetTable() { }

	public LocalizedAssetTable(TableReference tableReference) { }

	protected virtual LocalizedDatabase<AssetTable, AssetTableEntry> get_Database() { }

}

