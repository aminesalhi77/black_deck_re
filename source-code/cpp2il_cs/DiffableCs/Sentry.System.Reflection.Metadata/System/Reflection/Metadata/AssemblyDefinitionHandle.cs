namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	internal AssemblyDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(AssemblyDefinitionHandle other) { }

	public virtual int GetHashCode() { }

}

