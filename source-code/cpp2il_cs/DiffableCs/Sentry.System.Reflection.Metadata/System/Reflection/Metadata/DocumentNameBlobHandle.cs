namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentNameBlobHandle : IEquatable<DocumentNameBlobHandle>
{
	private readonly int _heapOffset; //Field offset: 0x0

	private DocumentNameBlobHandle(int heapOffset) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(DocumentNameBlobHandle other) { }

	internal static DocumentNameBlobHandle FromOffset(int heapOffset) { }

	public virtual int GetHashCode() { }

	public static BlobHandle op_Implicit(DocumentNameBlobHandle handle) { }

}

