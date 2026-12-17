namespace UnityEngine.Localization.Metadata;

[Nullable(0)]
[NullableContext(1)]
public abstract class SharedTableEntryMetadata : IMetadata, ISerializationCallbackReceiver
{
	[NullableContext(0)]
	private struct Entry
	{
		public long id; //Field offset: 0x0

	}

	[SerializeField]
	private List<Int64> m_Entries; //Field offset: 0x10
	[SerializeField]
	private List<Entry> m_SharedEntries; //Field offset: 0x18
	private HashSet<Int64> m_EntriesLookup; //Field offset: 0x20

	internal int Count
	{
		internal get { } //Length: 72
	}

	protected SharedTableEntryMetadata() { }

	internal int get_Count() { }

	internal bool IsRegistered(TableEntry entry) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void Register(TableEntry entry) { }

	internal void Unregister(TableEntry entry) { }

}

