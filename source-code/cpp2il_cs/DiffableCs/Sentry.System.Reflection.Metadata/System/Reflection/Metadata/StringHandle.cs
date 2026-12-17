namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct StringHandle : IEquatable<StringHandle>
{
	private readonly uint _value; //Field offset: 0x0

	private StringHandle(uint value) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(StringHandle other) { }

	internal static StringHandle FromOffset(int heapOffset) { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

}

