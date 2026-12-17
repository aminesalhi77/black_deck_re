namespace System.Reflection.Metadata;

internal readonly struct BlobHandle : IEquatable<BlobHandle>
{
	internal enum VirtualIndex : byte
	{
		Nil = 0,
		ContractPublicKeyToken = 1,
		ContractPublicKey = 2,
		AttributeUsage_AllowSingle = 3,
		AttributeUsage_AllowMultiple = 4,
		Count = 5
	}

	private readonly uint _value = 0u;

	internal uint RawValue => 0u;

	internal bool IsVirtual => false;

	private ushort VirtualValue => 0;

	private BlobHandle(uint value)
	{
	}

	internal static BlobHandle FromOffset(int heapOffset)
	{
		return default;
	}

	internal void SubstituteTemplateParameters(byte[] blob)
	{
	}

	internal int GetHeapOffset()
	{
		return 0;
	}

	internal VirtualIndex GetVirtualIndex()
	{
		return VirtualIndex.Nil;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(BlobHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
