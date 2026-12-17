namespace UnityEngine.Localization.Metadata;

[Nullable(0)]
[NullableContext(1)]
public class MetadataCollection : IMetadataCollection
{
	[SerializeReference]
	private List<IMetadata> m_Items; //Field offset: 0x10

	public bool HasData
	{
		 get { } //Length: 176
	}

	public override IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 8
	}

	public MetadataCollection() { }

	public override void AddMetadata(IMetadata md) { }

	public override bool Contains(IMetadata md) { }

	public bool get_HasData() { }

	public override IList<IMetadata> get_MetadataEntries() { }

	public override TObject GetMetadata() { }

	public override void GetMetadatas(IList<TObject> foundItems) { }

	public override IList<TObject> GetMetadatas() { }

	[NullableContext(0)]
	public bool HasMetadata() { }

	public override bool RemoveMetadata(IMetadata md) { }

}

