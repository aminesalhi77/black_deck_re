namespace UnityEngine.Localization;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LocalizedStringTable : LocalizedTable<StringTable, StringTableEntry>
{

	protected virtual LocalizedDatabase<StringTable, StringTableEntry> Database
	{
		 get { } //Length: 8
	}

	public LocalizedStringTable() { }

	public LocalizedStringTable(TableReference tableReference) { }

	protected virtual LocalizedDatabase<StringTable, StringTableEntry> get_Database() { }

}

