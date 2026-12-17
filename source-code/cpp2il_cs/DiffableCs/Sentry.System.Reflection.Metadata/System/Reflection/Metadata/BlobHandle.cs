namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct BlobHandle : IEquatable<BlobHandle>
{
	public enum VirtualIndex
	{
		Nil = 0,
		ContractPublicKeyToken = 1,
		ContractPublicKey = 2,
		AttributeUsage_AllowSingle = 3,
		AttributeUsage_AllowMultiple = 4,
		Count = 5,
	}

	private readonly uint _value; //Field offset: 0x0

	internal bool IsVirtual
	{
		internal get { } //Length: 12
	}

	internal uint RawValue
	{
		internal get { } //Length: 8
	}

	private ushort VirtualValue
	{
		private get { } //Length: 12
	}

	private BlobHandle(uint value) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(BlobHandle other) { }

	internal static BlobHandle FromOffset(int heapOffset) { }

	internal bool get_IsVirtual() { }

	internal uint get_RawValue() { }

	private ushort get_VirtualValue() { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

	internal VirtualIndex GetVirtualIndex() { }

	[NullableContext(1)]
	internal void SubstituteTemplateParameters(Byte[] blob) { }

}

