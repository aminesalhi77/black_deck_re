namespace UnityEngine.Localization.Tables;

[Nullable(0)]
[NullableContext(1)]
internal class TableEntryData
{
	[SerializeField]
	private long m_Id; //Field offset: 0x10
	[SerializeField]
	private string m_Localized; //Field offset: 0x18
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x20

	public long Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Localized
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MetadataCollection Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TableEntryData() { }

	public TableEntryData(long id) { }

	public TableEntryData(long id, string localized) { }

	public long get_Id() { }

	public string get_Localized() { }

	public MetadataCollection get_Metadata() { }

	public void set_Id(long value) { }

	public void set_Localized(string value) { }

	public void set_Metadata(MetadataCollection value) { }

}

