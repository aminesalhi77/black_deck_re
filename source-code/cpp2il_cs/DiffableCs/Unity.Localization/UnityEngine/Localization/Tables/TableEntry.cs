namespace UnityEngine.Localization.Tables;

[Nullable(0)]
[NullableContext(1)]
public class TableEntry : IMetadataCollection
{
	private SharedTableEntry m_SharedTableEntry; //Field offset: 0x10
	[CompilerGenerated]
	private LocalizationTable <Table>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TableEntryData <Data>k__BackingField; //Field offset: 0x20

	internal TableEntryData Data
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public string Key
	{
		 get { } //Length: 24
		 set { } //Length: 48
	}

	public long KeyId
	{
		 get { } //Length: 28
	}

	public string LocalizedValue
	{
		 get { } //Length: 28
	}

	public override IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 36
	}

	public SharedTableEntry SharedEntry
	{
		 get { } //Length: 84
	}

	public internal LocalizationTable Table
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public TableEntry() { }

	public override void AddMetadata(IMetadata md) { }

	public void AddSharedMetadata(SharedTableCollectionMetadata md) { }

	public void AddSharedMetadata(SharedTableEntryMetadata md) { }

	[NullableContext(0)]
	public void AddTagMetadata() { }

	public override bool Contains(IMetadata md) { }

	[CompilerGenerated]
	internal TableEntryData get_Data() { }

	public string get_Key() { }

	public long get_KeyId() { }

	public string get_LocalizedValue() { }

	public override IList<IMetadata> get_MetadataEntries() { }

	public SharedTableEntry get_SharedEntry() { }

	[CompilerGenerated]
	public LocalizationTable get_Table() { }

	public override TObject GetMetadata() { }

	public override void GetMetadatas(IList<TObject> foundItems) { }

	public override IList<TObject> GetMetadatas() { }

	[NullableContext(0)]
	public bool HasTagMetadata() { }

	public override bool RemoveMetadata(IMetadata md) { }

	public void RemoveSharedMetadata(SharedTableEntryMetadata md) { }

	public void RemoveSharedMetadata(SharedTableCollectionMetadata md) { }

	[NullableContext(0)]
	public void RemoveTagMetadata() { }

	[CompilerGenerated]
	internal void set_Data(TableEntryData value) { }

	public void set_Key(string value) { }

	[CompilerGenerated]
	internal void set_Table(LocalizationTable value) { }

	public virtual string ToString() { }

}

