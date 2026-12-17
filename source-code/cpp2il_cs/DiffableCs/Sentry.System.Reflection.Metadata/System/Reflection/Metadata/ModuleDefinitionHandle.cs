namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	internal ModuleDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ModuleDefinitionHandle other) { }

	public virtual int GetHashCode() { }

}

