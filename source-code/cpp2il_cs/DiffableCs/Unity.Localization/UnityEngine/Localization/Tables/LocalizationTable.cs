namespace UnityEngine.Localization.Tables;

[Nullable(0)]
[NullableContext(1)]
public abstract class LocalizationTable : ScriptableObject, IMetadataCollection, IComparable<LocalizationTable>
{
	[SerializeField]
	private LocaleIdentifier m_LocaleId; //Field offset: 0x18
	[FormerlySerializedAs("m_KeyDatabase")]
	[HideInInspector]
	[SerializeField]
	private SharedTableData m_SharedData; //Field offset: 0x28
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x30
	[SerializeField]
	private List<TableEntryData> m_TableData; //Field offset: 0x38

	public LocaleIdentifier LocaleIdentifier
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public override IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 28
	}

	public SharedTableData SharedData
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string TableCollectionName
	{
		 get { } //Length: 36
	}

	internal List<TableEntryData> TableData
	{
		internal get { } //Length: 8
	}

	protected LocalizationTable() { }

	public override void AddMetadata(IMetadata md) { }

	public override int CompareTo(LocalizationTable other) { }

	public override bool Contains(IMetadata md) { }

	public abstract void CreateEmpty(TableEntryReference entryReference) { }

	protected long FindKeyId(string key, bool addKey) { }

	public LocaleIdentifier get_LocaleIdentifier() { }

	public override IList<IMetadata> get_MetadataEntries() { }

	public SharedTableData get_SharedData() { }

	public string get_TableCollectionName() { }

	internal List<TableEntryData> get_TableData() { }

	public override TObject GetMetadata() { }

	public override void GetMetadatas(IList<TObject> foundItems) { }

	public override IList<TObject> GetMetadatas() { }

	public override bool RemoveMetadata(IMetadata md) { }

	public void set_LocaleIdentifier(LocaleIdentifier value) { }

	public void set_SharedData(SharedTableData value) { }

	public virtual string ToString() { }

	private void VerifySharedTableDataIsNotNull() { }

}

