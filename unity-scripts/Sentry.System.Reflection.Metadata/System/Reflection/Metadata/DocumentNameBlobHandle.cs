namespace System.Reflection.Metadata;

internal readonly struct DocumentNameBlobHandle : IEquatable<DocumentNameBlobHandle>
{
	private readonly int _heapOffset = 0;

	private DocumentNameBlobHandle(int heapOffset)
	{
	}

	internal static DocumentNameBlobHandle FromOffset(int heapOffset)
	{
		return default;
	}

	public static implicit operator BlobHandle(DocumentNameBlobHandle handle)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(DocumentNameBlobHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
