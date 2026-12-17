namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Document
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private DocumentHandle Handle
	{
		private get { } //Length: 8
	}

	public DocumentNameBlobHandle Name
	{
		 get { } //Length: 56
	}

	[NullableContext(1)]
	internal Document(MetadataReader reader, DocumentHandle handle) { }

	private DocumentHandle get_Handle() { }

	public DocumentNameBlobHandle get_Name() { }

}

